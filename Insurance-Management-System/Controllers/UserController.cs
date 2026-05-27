using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;


namespace Project_Stage.Controllers
{
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Champs invalides.";
                return View(login);
            }

            
            var existingUser = await _context.users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == login.Email);

            if (existingUser == null)
            {
                ViewBag.Message = "Email non trouvé.";
                return View(login);
            }

            if (existingUser.Password != login.Password)
            {
                ViewBag.Message = "Mot de passe incorrect.";
                return View(login);
            }

            
            HttpContext.Session.SetInt32("UserId", existingUser.Id);
            HttpContext.Session.SetString("UserEmail", existingUser.Email);
            HttpContext.Session.SetString("UserRole", existingUser.Role?.Nom ?? "");
            HttpContext.Session.SetString("UserName", existingUser.FullName);
            

            
            if (existingUser.Role != null)
            {
                if (existingUser.Role.Nom == "Admin")
                {
                    return RedirectToAction("List", "Admin");
                }
                else if (existingUser.Role.Nom == "Client")
                {
                    return RedirectToAction("List", "Contrat");
                }
            }

            ViewBag.Message = "Rôle utilisateur non reconnu.";
            return View(login);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "User");
        }


        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {

            if (ModelState.ContainsKey("RoleId"))
            {
                ModelState.Remove("RoleId");
            }


            var clientRole = await _context.Role.FirstOrDefaultAsync(r => r.Nom == "Client");

            if (clientRole == null)
            {

                ModelState.AddModelError(string.Empty, "Erreur de configuration: Le rôle 'Client' est introuvable. Veuillez contacter l'administrateur.");
            }
            else
            {

                user.RoleId = clientRole.Id;
            }


            if (!user.DateNaissance.HasValue)
            {
                ModelState.AddModelError("DateNaissance", "La date de naissance est requise.");
            }
            else
            {
                var birthDate = user.DateNaissance.Value;
                var today = DateTime.Today;
                int age = today.Year - birthDate.Year;
                if (birthDate.Date > today.AddYears(-age)) age--;

                if (age < 18)
                {
                    ModelState.AddModelError("DateNaissance", "Vous devez avoir au moins 18 ans pour vous inscrire.");
                }
            }

  
            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                var existing = await _context.users.FirstOrDefaultAsync(u => u.Email == user.Email);
                if (existing != null)
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                }
            }


            if (!ModelState.IsValid)
            {
              
                return View(user);
            }

            _context.users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Recharger()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var user = await _context.users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return RedirectToAction("Login", "User");
            }

            ViewBag.Balance = user.Balance;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Recharger(decimal montant)
        {
            if (montant <= 0)
            {
                ModelState.AddModelError("", "Le montant doit être supérieur à 0.");
                return View();
            }

            var email = HttpContext.Session.GetString("UserEmail");
            var user = await _context.users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                return RedirectToAction("Login", "User");
            }

            user.Balance += montant;
            _context.users.Update(user);
            await _context.SaveChangesAsync();

            TempData["Message"] = $"Votre solde a été rechargé de {montant} $ avec succès.";
            return RedirectToAction("Recharger");
        }


    }
}
