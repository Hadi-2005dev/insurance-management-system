using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Project_Stage.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Project_Stage.Controllers
{
    public class AdminSinistreController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminSinistreController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sinistres = await _context.Sinistres
                .Include(s => s.Client)
                .Include(s => s.Contrat)
                .Include(s => s.TypeSinistre)
                .ToListAsync();

            return View(sinistres);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            ViewBag.Users = new SelectList(await _context.users.ToListAsync(), "Id", "FullName");
            ViewBag.TypeSinistreList = new SelectList(await _context.TypeSinistres.ToListAsync(), "Id", "Libelle");
            ViewBag.ContratList = new SelectList(await _context.contrats.ToListAsync(), "Id", "Description");

            if (id == null || id == 0)
                return NotFound();

            var sinistre = await _context.Sinistres
                .Include(s => s.Client)
                .Include(s => s.Contrat)
                .Include(s => s.TypeSinistre)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sinistre == null)
                return NotFound();

            ViewBag.Users = new SelectList(await _context.users.ToListAsync(), "Id", "FullName", sinistre.ClientId);
            ViewBag.TypeSinistreList = new SelectList(await _context.TypeSinistres.ToListAsync(), "Id", "Libelle", sinistre.TypeSinistreId);
            ViewBag.ContratList = new SelectList(await _context.contrats.ToListAsync(), "Id", "Description", sinistre.ContratId);

            var currentUserId = GetCurrentUserId();

            var commentaire = await _context.CommentairesSinistre
                .Where(c => c.SinistreId == sinistre.Id && c.UserId == currentUserId)
                .Select(c => c.Message)
                .FirstOrDefaultAsync();

            ViewBag.Commentaire = commentaire ?? "";

            return View(sinistre);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Sinistre sinistre, string Commentaire)
        {
            if (id != sinistre.Id)
                return NotFound();

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return Unauthorized();

            if (ModelState.IsValid)
            {
                _context.Update(sinistre);
                _context.SaveChanges();

                if (!string.IsNullOrWhiteSpace(Commentaire))
                {
                    var commentaireExistant = _context.CommentairesSinistre
                        .FirstOrDefault(c => c.SinistreId == sinistre.Id && c.UserId == userId.Value);

                    if (commentaireExistant != null)
                    {
                        
                        commentaireExistant.Message = Commentaire;
                        commentaireExistant.DateMessage = DateTime.Now;
                        _context.Update(commentaireExistant);
                    }
                    else
                    {
                        
                        var nouveauCommentaire = new CommentaireSinistre
                        {
                            SinistreId = sinistre.Id,
                            UserId = userId.Value,
                            Message = Commentaire,
                            DateMessage = DateTime.Now
                        };
                        _context.CommentairesSinistre.Add(nouveauCommentaire);
                    }

                    _context.SaveChanges();
                }

                return RedirectToAction(nameof(Index));
            }

            
            ViewBag.TypeSinistreList = new SelectList(_context.TypeSinistres, "Id", "Libelle", sinistre.TypeSinistreId);
            ViewBag.ContratList = new SelectList(_context.contrats, "Id", "Description", sinistre.ContratId);
            ViewBag.Users = new SelectList(_context.users, "Id", "FullName", sinistre.ClientId);

            
            var existingComment = _context.CommentairesSinistre
                .FirstOrDefault(c => c.SinistreId == sinistre.Id && c.UserId == userId.Value);
            ViewBag.Commentaire = existingComment?.Message ?? "";

            return View(sinistre);
        }



        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sinistre = await _context.Sinistres
                .Include(s => s.Client)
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

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                return userId;

            string userIdString = HttpContext.Session.GetString("UserId");
            if (!string.IsNullOrEmpty(userIdString) && int.TryParse(userIdString, out int userIdFromSession))
                return userIdFromSession;

            return 0;
        }
    }
}