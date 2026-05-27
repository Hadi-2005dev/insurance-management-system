using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;


namespace Project_Stage.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")) &&
                   HttpContext.Session.GetString("UserRole") == "Admin";
        }

        public IActionResult List(string search)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "User");

            var users = _context.users.Include(u => u.Role).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                users = users.Where(u =>
                    u.FullName.Contains(search) ||
                    u.Email.Contains(search) ||
                    u.Role.Nom.Contains(search));
            }

            return View(users.ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "User");

            var user = await _context.users
                .Include(u => u.Role)
                .Include(u => u.contrats)
                    .ThenInclude(c => c.ContractType)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "User");

            var user = await _context.users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return NotFound();

            var roles = await _context.Role.ToListAsync();

            var model = new UserEditViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Telephone = user.Telephone,
                Adresse = user.Adresse,
                DateNaissance = user.DateNaissance,
                RoleId = user.RoleId,
                AvailableRoles = roles
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditViewModel model)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "User");

            model.AvailableRoles = await _context.Role.ToListAsync();

            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.users.FindAsync(model.Id);
            if (user == null)
                return NotFound();

            // L'admin ne peut modifier que le rôle
            user.RoleId = model.RoleId;

            await _context.SaveChangesAsync();
            return RedirectToAction("List");
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "User");

            var user = await _context.users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "User");

            var user = await _context.users.FindAsync(id);
            if (user == null)
                return NotFound();

            
            int? currentId = HttpContext.Session.GetInt32("UserId");
            bool currentuser = currentId.HasValue && currentId.Value == user.Id;

            _context.users.Remove(user);
            await _context.SaveChangesAsync();

            if (currentuser)
            {
                HttpContext.Session.Clear(); 
                return RedirectToAction("Login", "User");
            }

            return RedirectToAction("List");
        }
    }
}
