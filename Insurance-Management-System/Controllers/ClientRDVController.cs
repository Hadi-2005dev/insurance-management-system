using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;


namespace Project_Stage.Controllers
{
    public class ClientRDVController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientRDVController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> MesRendezVous()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "User");

            var rdvs = await _context.RendezVous
                .Where(r => r.UserId == userId)
                .OrderBy(r => r.DateHeure)
                .ToListAsync();

            return View(rdvs);
        }

      
        public IActionResult CreateRendezVous()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRendezVous(RendezVous rdv)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "User");

            rdv.UserId = userId.Value;
            rdv.Statut = "En attente";

            _context.RendezVous.Add(rdv);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MesRendezVous));
        }

        [HttpGet]
        public async Task<IActionResult> EditRendezVous(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || id == null)
                return RedirectToAction("Login", "User");

            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null || rdv.UserId != userId)
                return RedirectToAction(nameof(MesRendezVous));

            return View(rdv);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRendezVous(int id, RendezVous rdv)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || id != rdv.Id)
                return RedirectToAction("Login", "User");

            var rdvExistant = await _context.RendezVous.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);
            if (rdvExistant == null || rdvExistant.UserId != userId)
                return RedirectToAction(nameof(MesRendezVous));

            if (ModelState.IsValid)
            {
                rdv.UserId = userId.Value;
                _context.Update(rdv);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MesRendezVous));
            }

            return View(rdv);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteRendezVous(int? id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null || id == null)
                return RedirectToAction("Login", "User");

            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null || rdv.UserId != userId)
                return RedirectToAction(nameof(MesRendezVous));

            return View(rdv);
        }

        
        [HttpPost, ActionName("DeleteRendezVous")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRendezVousConfirmed(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "User");

            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv == null || rdv.UserId != userId)
                return RedirectToAction(nameof(MesRendezVous));

            _context.RendezVous.Remove(rdv);    
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MesRendezVous));
        }
    }
}
