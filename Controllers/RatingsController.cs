using CovoiturageApp.Data;
using CovoiturageApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CovoiturageApp.Controllers
{
    [Authorize]
    public class RatingsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RatingsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // POST /Ratings/Donner
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Donner(int offreId, int stars, string? comment)
        {
            var offre = await _context.Offres.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == offreId);
            if (offre == null) return NotFound();

            var raterId = _userManager.GetUserId(User)!;
            if (raterId == offre.UserId)
            {
                TempData["Error"] = "Vous ne pouvez pas vous noter vous-même.";
                return RedirectToAction("Details", "Offres", new { id = offreId });
            }

            // Update or insert
            var existing = await _context.Ratings.FirstOrDefaultAsync(r => r.RaterUserId == raterId && r.OffreId == offreId);
            if (existing != null)
            {
                existing.Stars = stars;
                existing.Comment = comment;
                existing.DateCreation = DateTime.Now;
            }
            else
            {
                _context.Ratings.Add(new Rating
                {
                    Stars = stars,
                    Comment = comment,
                    RatedUserId = offre.UserId,
                    RaterUserId = raterId,
                    OffreId = offreId
                });
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Votre note a été enregistrée !";
            return RedirectToAction("Details", "Offres", new { id = offreId });
        }

        // GET /Ratings/Profil/{userId}
        public async Task<IActionResult> Profil(string userId)
        {
            var user = await _userManager.Users
                .Include(u => u.RatingsRecus).ThenInclude(r => r.RaterUser)
                .Include(u => u.RatingsRecus).ThenInclude(r => r.Offre)
                .Include(u => u.Offres)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return NotFound();
            return View(user);
        }
    }
}
