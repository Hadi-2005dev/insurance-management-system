using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;



namespace Project_Stage.Controllers
{
    public class SinistreController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SinistreController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "User");

            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login", "User");

            List<Sinistre> sinistres;

            if (role == "Admin")
            {
                sinistres = await _context.Sinistres
                    .Include(s => s.Contrat)
                    .Include(s => s.TypeSinistre)
                    .Include(s => s.Commentaires)
                    .ToListAsync();
            }
            else
            {
                sinistres = await _context.Sinistres
                    .Where(s => s.ClientId == userId.Value)
                    .Include(s => s.Contrat)
                    .Include(s => s.TypeSinistre)
                    .Include(s => s.Commentaires)
                    .ToListAsync();
            }

            return View(sinistres);
        }

        
        public IActionResult Create() 
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            
            var contrats = _context.contrats
                .Include(c => c.ContractType)
                .Where(c => c.UserId == userId.Value)
                .ToList();

            var contratsForDropdown = contrats.Select(c => new
            {
                c.Id,
                DisplayName = c.ContractType != null ? c.ContractType.Name : c.Description
            }).ToList();

            ViewBag.TypeSinistreList = new SelectList(_context.TypeSinistres.ToList(), "Id", "Libelle");
            ViewBag.ContratsClient = new SelectList(contratsForDropdown, "Id", "DisplayName");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sinistre sinistre)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (!ModelState.IsValid)
            {

                var allErrors = ModelState
                    .SelectMany(ms => ms.Value.Errors.Select(e => new { Field = ms.Key, Error = e.ErrorMessage }))
                    .ToList();

                foreach (var item in allErrors)
                {
                    Console.WriteLine($"[ModelState] Champ : {item.Field} - Erreur : {item.Error}");
                }


                var contrats = await _context.contrats
                    .Include(c => c.ContractType)
                    .Where(c => c.UserId == userId.Value)
                    .ToListAsync();

                var contratsForDropdown = contrats.Select(c => new
                {
                    c.Id,
                    DisplayName = c.ContractType != null ? c.ContractType.Name : c.Description
                }).ToList();

                ViewBag.TypeSinistreList = new SelectList(
                    await _context.TypeSinistres.ToListAsync(),
                    "Id", "Libelle", sinistre.TypeSinistreId
                );

                ViewBag.ContratsClient = new SelectList(
                    contratsForDropdown, "Id", "DisplayName", sinistre.ContratId
                );

                
                return View(sinistre);
            }


            sinistre.ClientId = userId.Value;
            sinistre.DateEvenement= DateTime.Now;
            sinistre.Statut = "En attente";

            _context.Sinistres.Add(sinistre);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        public async Task<IActionResult> Edit(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            if (id == null) return NotFound();

            var sinistre = await _context.Sinistres.FindAsync(id);
            if (sinistre == null) return NotFound();

            ViewBag.TypeSinistreList = new SelectList(_context.TypeSinistres.ToList(), "Id", "Libelle", sinistre.TypeSinistreId);
            ViewBag.ContratsClient = new SelectList(_context.contrats.ToList(), "Id", "Description", sinistre.ContratId);
            ViewBag.Statuts = new SelectList(new[] { "En attente", "Accepté", "Rejeté" }, sinistre.Statut);

            return View(sinistre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Sinistre sinistre)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }
            if (id != sinistre.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    
                    var existingSinistre = await _context.Sinistres.FirstOrDefaultAsync(s => s.Id == id);
                    if (existingSinistre == null)
                        return NotFound();

                    
                    existingSinistre.TypeSinistreId = sinistre.TypeSinistreId;
                    existingSinistre.ContratId = sinistre.ContratId;
                    existingSinistre.Lieu = sinistre.Lieu;
                    existingSinistre.Description = sinistre.Description;
                    existingSinistre.DateEvenement = sinistre.DateEvenement;

                    
                    var role = HttpContext.Session.GetString("UserRole");
                    if (role == "Admin")
                        existingSinistre.Statut = sinistre.Statut;

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Sinistres.Any(e => e.Id == sinistre.Id))
                        return NotFound();
                    else
                        throw;
                }
            }

            
            ViewBag.TypeSinistreList = new SelectList(_context.TypeSinistres.ToList(), "Id", "Libelle", sinistre.TypeSinistreId);
            ViewBag.ContratsClient = new SelectList(_context.contrats.ToList(), "Id", "Description", sinistre.ContratId);
            ViewBag.Statuts = new SelectList(new[] { "En attente", "Accepté", "Rejeté" }, sinistre.Statut);

            return View(sinistre);
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sinistre = await _context.Sinistres
                .Include(s => s.Contrat)
                .Include(s => s.TypeSinistre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sinistre == null) return NotFound();

            return View(sinistre);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sinistre = await _context.Sinistres.FindAsync(id);
            if (sinistre != null)
            {
                _context.Sinistres.Remove(sinistre);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}