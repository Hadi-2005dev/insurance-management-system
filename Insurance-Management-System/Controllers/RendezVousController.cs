using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;

namespace Project_Stage.Controllers
{
    public class RendezVousController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RendezVousController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> List()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("Login", "User");

            var rdvs = await _context.RendezVous
                .Include(r => r.client)
                .OrderBy(r => r.DateHeure)
                .ToListAsync();

            return View(rdvs);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var rdv = await _context.RendezVous
                .Include(r => r.client)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (rdv == null) return NotFound();

            return View(rdv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RendezVous rendezVous)
        {
            if (!ModelState.IsValid)
                return View(rendezVous);

            var rdvExistant = await _context.RendezVous.FindAsync(id);
            if (rdvExistant == null) return NotFound();

            rdvExistant.DateHeure = rendezVous.DateHeure;
            rdvExistant.Description = rendezVous.Description;
            rdvExistant.Statut = rendezVous.Statut;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(List));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var rdv = await _context.RendezVous
                .Include(r => r.client)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (rdv == null) return NotFound();

            return View(rdv);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rdv = await _context.RendezVous.FindAsync(id);
            if (rdv != null)
            {
                _context.RendezVous.Remove(rdv);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(List));
        }
    }
}
