using Microsoft.AspNetCore.Mvc;
using Project_Stage.Models;
using Project_Stage.Models.ViewModels;


namespace Project_Stage.Controllers
{
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int? GetUserId()
        {
            return HttpContext.Session.GetInt32("UserId");
        }


        [HttpGet]
        public IActionResult EditProfile()
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "User");

            var user = _context.users.FirstOrDefault(u => u.Id == userId.Value);
            if (user == null)
                return NotFound();

            var vm = new EditProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Telephone = user.Telephone,
                    
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(EditProfileViewModel model)
        {
            var userId = GetUserId();
            if (userId == null)
                return RedirectToAction("Login", "User");

            if (!ModelState.IsValid)
                return View(model);

            var user = _context.users.FirstOrDefault(u => u.Id == userId.Value);
            if (user == null)
                return NotFound();

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.Telephone = model.Telephone;
            user.Password = model.password;
            if (!string.IsNullOrWhiteSpace(model.password))
            {
                user.Password = model.password; 
            }
            _context.SaveChanges();

            TempData["Success"] = "Profil mis à jour avec succes !";
            return RedirectToAction("EditProfile");
        }

    }
}
