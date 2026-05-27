using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;


namespace Project_Stage.Controllers
{
    public class AdminContractTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminContractTypesController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")) ||
               HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "User");
            }

            var types = await _context.ContractTypes.ToListAsync();
            return View(types);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractType contractType)
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")) ||
               HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "User");
            }

            if (!ModelState.IsValid)
            {
                return View(contractType);
            }

            _context.ContractTypes.Add(contractType);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

     
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            

            var type = await _context.ContractTypes.FindAsync(id);
            if (type == null)
            {
                return NotFound();
            }
            return View(type);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ContractType contractType)
        {

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UserEmail")) ||
               HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Login", "User");
            }

            if (!ModelState.IsValid)
            {
                return View(contractType);
            }

            var existingType = await _context.ContractTypes.FindAsync(id);
            if (existingType == null)
            {
                return NotFound();
            }

            existingType.Name = contractType.Name;
            existingType.Montant = contractType.Montant; 
            existingType.IsActive = contractType.IsActive;
            existingType.Description = contractType.Description;

            await _context.SaveChangesAsync();



            return RedirectToAction(nameof(Index));
        }

    }
}
    