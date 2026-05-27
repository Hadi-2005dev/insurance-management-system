using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;

public class ContratController : Controller
{
    private readonly ApplicationDbContext _context;

    public ContratController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Liste des contrats selon le rôle
    public async Task<IActionResult> List()
    {
        var role = HttpContext.Session.GetString("UserRole");
        var userId = HttpContext.Session.GetInt32("UserId");

        User? user = null;
        if (userId.HasValue)
        {
            user = await _context.users.FindAsync(userId.Value);
        }

        if (string.IsNullOrEmpty(role) || user == null)
        {
            TempData["ErrorMessage"] = "Votre session a expiré ou vous n'êtes pas connecté. Veuillez vous reconnecter.";
            return RedirectToAction("Login", "User");
        }

        if (role == "Admin")
        {
            var allContrats = await _context.contrats
                .Include(c => c.user)
                .Include(c => c.ContractType)
                .ToListAsync();

            return View(allContrats);
        }
        else
        {
            var mesContrats = await _context.contrats
                .Where(c => c.UserId == user.Id)
                .Include(c => c.user)
                .Include(c => c.ContractType)
                .ToListAsync();

            if (!mesContrats.Any() && role == "Client")
            {
                TempData["InfoMessage"] = "Aucun contrat trouvé pour votre compte.";
            }

            return View(mesContrats);
        }
    }

    // Détails d’un contrat
    public async Task<IActionResult> Details(int id)
    {
        var contrat = await _context.contrats
            .Include(c => c.user)
            .Include(c => c.ContractType)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contrat == null)
            return NotFound();

        return View(contrat);
    }

    // GET : Création d’un contrat
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
        {
            TempData["ErrorMessage"] = "Veuillez vous connecter pour créer un contrat.";
            return RedirectToAction("Login", "User");
        }

        var user = await _context.users.FindAsync(userId.Value);

        var types = await _context.ContractTypes
            .Where(t => t.IsActive)
            .ToListAsync();

        ViewBag.TypesContrats = new SelectList(types, "Id", "Name");
        ViewBag.Balance = user.Balance;

        return View();
    }

    // POST : Création d’un contrat
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Contrat contrat)
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
        {
            TempData["ErrorMessage"] = "Utilisateur non connecté ou session expirée.";
            return RedirectToAction("Login", "User");
        }

        var user = await _context.users.FindAsync(userId.Value);
        ViewBag.Balance = user.Balance;

        var types = await _context.ContractTypes.Where(t => t.IsActive).ToListAsync();
        ViewBag.TypesContrats = new SelectList(types, "Id", "Name", contrat.contract_type_id);

        if (contrat.DateDebut >= contrat.DateFin)
            ModelState.AddModelError("DateFin", "La date de fin doit être après la date de début.");

        if ((contrat.DateFin - contrat.DateDebut).TotalDays < 365)
            ModelState.AddModelError("DateFin", "La durée du contrat doit être au minimum d'un an.");

        if (!ModelState.IsValid)
            return View(contrat);

        var type = await _context.ContractTypes.FindAsync(contrat.contract_type_id);
        if (type == null)
        {
            ModelState.AddModelError("contract_type_id", "Type d'assurance invalide.");
            return View(contrat);
        }

        contrat.Montant = type.Montant;

        if (user.Balance < contrat.Montant)
        {
            ModelState.AddModelError("", "Fonds insuffisants. Veuillez recharger votre solde ou contacter votre banque.");
            return View(contrat);
        }

        user.Balance -= contrat.Montant;
        contrat.UserId = user.Id;
        contrat.DateDebut = DateTime.Now;

        _context.contrats.Add(contrat);

        var paiement = new Paiement
        {
            ClientId = user.Id,
            DatePaiement = DateTime.Now,
            Montant = contrat.Montant
        };
        _context.Paiements.Add(paiement);

        _context.users.Update(user);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Contrat créé avec succès!";
        return RedirectToAction("List");
    }

    // GET : Edition d’un contrat
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var contrat = await _context.contrats.FindAsync(id);
        if (contrat == null)
            return NotFound();

        var userId = HttpContext.Session.GetInt32("UserId");
        if (!userId.HasValue)
        {
            TempData["ErrorMessage"] = "Veuillez vous connecter pour modifier un contrat.";
            return RedirectToAction("Login", "User");
        }

        var user = await _context.users.FindAsync(userId.Value);

        var types = await _context.ContractTypes.Where(t => t.IsActive).ToListAsync();
        ViewBag.TypesContrats = new SelectList(types, "Id", "Name", contrat.contract_type_id);
        ViewBag.Balance = user.Balance;

        return View(contrat);
    }

    // POST : Edition d’un contrat
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Contrat contrat)
    {
        if (id != contrat.Id)
            return BadRequest();

        var contratExistant = await _context.contrats.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (contratExistant == null)
            return NotFound();

        var types = await _context.ContractTypes.Where(t => t.IsActive).ToListAsync();
        ViewBag.TypesContrats = new SelectList(types, "Id", "Name", contrat.contract_type_id);

        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId.HasValue)
        {
            var user = await _context.users.FindAsync(userId.Value);
            ViewBag.Balance = user.Balance;
        }

        if (contrat.DateDebut >= contrat.DateFin)
            ModelState.AddModelError("DateFin", "La date de fin doit être après la date de début.");

        if ((contrat.DateFin - contrat.DateDebut).TotalDays < 365)
            ModelState.AddModelError("DateFin", "La durée du contrat doit être au minimum d'un an.");

        if (!ModelState.IsValid)
            return View(contrat);

        contratExistant.DateDebut = contrat.DateDebut;
        contratExistant.DateFin = contrat.DateFin;
        contratExistant.contract_type_id = contrat.contract_type_id;
        contratExistant.Description = contrat.Description;

        var type = await _context.ContractTypes.FindAsync(contrat.contract_type_id);
        if (type != null)
            contratExistant.Montant = type.Montant;

        _context.Entry(contratExistant).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Contrat modifié avec succès!";
        return RedirectToAction("List");
    }

    // GET : Suppression d’un contrat
    public async Task<IActionResult> Delete(int id)
    {
        var contrat = await _context.contrats.FirstOrDefaultAsync(c => c.Id == id);
        if (contrat == null)
            return NotFound();

        return View(contrat);
    }

    // POST : Confirmation suppression
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var contrat = await _context.contrats.FirstOrDefaultAsync(c => c.Id == id);
        if (contrat != null)
        {
            _context.contrats.Remove(contrat);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Contrat supprimé avec succès!";
        }
        else
        {
            TempData["ErrorMessage"] = "Contrat non trouvé.";
        }

        return RedirectToAction("List");
    }
}
