using CovoiturageApp.Data;
using CovoiturageApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using CovoiturageApp.Hubs;

namespace CovoiturageApp.Controllers
{
    public class OffresController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<ChatHub> _hubContext;

        public OffresController(AppDbContext context, UserManager<ApplicationUser> userManager, IHubContext<ChatHub> hubContext)
        {
            _context = context;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        // GET /Offres?villeDepart=&villeArrivee=&date=&prixMax=&placesMin=
        public async Task<IActionResult> Index(string? villeDepart, string? villeArrivee,
            DateTime? date, decimal? prixMax, int? placesMin)
        {
            var offres = _context.Offres
                .Include(o => o.User).ThenInclude(u => u.RatingsRecus)
                .AsQueryable();

            if (!string.IsNullOrEmpty(villeDepart))
                offres = offres.Where(o => o.VilleDepart.Contains(villeDepart));
            if (!string.IsNullOrEmpty(villeArrivee))
                offres = offres.Where(o => o.VilleArrivee.Contains(villeArrivee));
            if (date.HasValue)
                offres = offres.Where(o => o.DateDepart.Date == date.Value.Date);
            if (prixMax.HasValue)
                offres = offres.Where(o => o.Prix <= prixMax.Value);
            if (placesMin.HasValue)
                offres = offres.Where(o => o.NombrePlaces >= placesMin.Value);

            offres = offres.Where(o => o.EstActif).OrderBy(o => o.DateDepart);

            ViewBag.VilleDepart = villeDepart;
            ViewBag.VilleArrivee = villeArrivee;
            ViewBag.Date = date?.ToString("yyyy-MM-dd");
            ViewBag.PrixMax = prixMax;
            ViewBag.PlacesMin = placesMin;

            return View(await offres.ToListAsync());
        }

        // GET /Offres/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var offre = await _context.Offres
                .Include(o => o.User).ThenInclude(u => u.RatingsRecus)
                .Include(o => o.Ratings).ThenInclude(r => r.RaterUser)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offre == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User);
            ViewBag.CurrentUserId = currentUserId;
            ViewBag.UserRating = offre.Ratings.FirstOrDefault(r => r.RaterUserId == currentUserId);

            return View(offre);
        }

        [Authorize]
        public IActionResult Create() => View();

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Offre offre)
        {
            if (!ModelState.IsValid) return View(offre);

            offre.UserId = _userManager.GetUserId(User)!;
            offre.DateCreation = DateTime.Now;
            offre.EstActif = true;

            _context.Offres.Add(offre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Votre offre a été publiée !";
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> MesOffres()
        {
            var userId = _userManager.GetUserId(User);
            var offres = await _context.Offres
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.DateCreation)
                .ToListAsync();
            return View(offres);
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null) return NotFound();
            if (offre.UserId != _userManager.GetUserId(User)) return Forbid();
            return View(offre);
        }

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Offre model)
        {
            var offre = await _context.Offres
                .Include(o => o.Reservations)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (offre == null) return NotFound();
            if (offre.UserId != _userManager.GetUserId(User)) return Forbid();

            // Clear validation errors for User and UserId which we set manually
            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            offre.VilleDepart = model.VilleDepart;
            offre.AdresseDepart = model.AdresseDepart;
            offre.VilleArrivee = model.VilleArrivee;
            offre.AdresseArrivee = model.AdresseArrivee;
            offre.LatDepart = model.LatDepart;
            offre.LngDepart = model.LngDepart;
            offre.LatArrivee = model.LatArrivee;
            offre.LngArrivee = model.LngArrivee;
            offre.DateDepart = model.DateDepart;
            offre.NombrePlaces = model.NombrePlaces;
            offre.Prix = model.Prix;
            offre.Remarques = model.Remarques;

            await _context.SaveChangesAsync();

            // Notify all users who have reservations (Accepted or Pending) on this offer
            var passengersToNotify = offre.Reservations
                .Where(r => r.Status == "Acceptee" || r.Status == "EnAttente")
                .Select(r => r.PassengerId)
                .Distinct()
                .ToList();

            foreach (var passengerId in passengersToNotify)
            {
                var notification = new Notification
                {
                    UserId = passengerId,
                    Contenu = $"Le trajet {offre.VilleDepart} → {offre.VilleArrivee} auquel vous êtes inscrit a été modifié par le conducteur.",
                    Type = "OffreModifiee",
                    OffreId = offre.Id,
                    DateCreation = DateTime.Now
                };
                _context.Notifications.Add(notification);
                await _context.SaveChangesAsync();

                // Push SignalR notification
                await _hubContext.Clients.User(passengerId).SendAsync("ReceiveNotification", new
                {
                    id = notification.Id,
                    contenu = notification.Contenu,
                    date = notification.DateCreation.ToString("dd/MM HH:mm"),
                    offreId = notification.OffreId
                });
            }

            TempData["Success"] = "Votre offre a été modifiée avec succès !";
            return RedirectToAction(nameof(MesOffres));
        }

        [HttpPost, Authorize, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var offre = await _context.Offres.FindAsync(id);
            if (offre == null) return NotFound();
            if (offre.UserId != _userManager.GetUserId(User)) return Forbid();

            _context.Offres.Remove(offre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Offre supprimée.";
            return RedirectToAction(nameof(MesOffres));
        }
    }
}
