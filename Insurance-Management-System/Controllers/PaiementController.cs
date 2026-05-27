using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Project_Stage.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Project_Stage.Controllers
{
    public class PaiementController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PaiementController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Historique()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "User");

            var paiements = await _context.Paiements
                .Where(p => p.ClientId == userId.Value)
                .OrderBy(p => p.DatePaiement)
                .ToListAsync();

            return View(paiements);
        }
    }
}
