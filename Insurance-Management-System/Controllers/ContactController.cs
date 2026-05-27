using Microsoft.AspNetCore.Mvc;

using Project_Stage.Models;

namespace Project_Stage.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Message message)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {    
                return RedirectToAction("Login", "User");
            }

            if (ModelState.IsValid)
            {
                _context.Messages.Add(message);
                await _context.SaveChangesAsync();
                ViewBag.Message = "Merci pour votre message. Nous vous répondrons dès que possible.";
                ModelState.Clear();
                return View();
            }

            return View(message);
        }
    }
}
