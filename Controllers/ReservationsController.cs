using CovoiturageApp.Data;
using CovoiturageApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using CovoiturageApp.Hubs;

namespace CovoiturageApp.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<ChatHub> _hubContext;

        public ReservationsController(AppDbContext context, UserManager<ApplicationUser> userManager, IHubContext<ChatHub> hubContext)
        {
            _context = context;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        // POST: /Reservations/Reserve
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reserve(int offreId, int nombrePlaces)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var offre = await _context.Offres.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == offreId);
            if (offre == null) return NotFound();

            if (offre.UserId == user.Id)
            {
                TempData["Error"] = "Vous ne pouvez pas réserver votre propre trajet.";
                return RedirectToAction("Details", "Offres", new { id = offreId });
            }

            if (nombrePlaces <= 0 || nombrePlaces > offre.NombrePlaces)
            {
                TempData["Error"] = "Nombre de places invalide ou insuffisant.";
                return RedirectToAction("Details", "Offres", new { id = offreId });
            }

            var reservation = new Reservation
            {
                OffreId = offreId,
                PassengerId = user.Id,
                NombrePlaces = nombrePlaces,
                Status = "EnAttente",
                DateReservation = DateTime.Now
            };

            // Deduct seats immediately
            offre.NombrePlaces -= nombrePlaces;

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            // Create notification for driver
            var notification = new Notification
            {
                UserId = offre.UserId,
                Contenu = $"{user.Prenom} {user.Nom} a demandé une réservation de {nombrePlaces} place(s) pour votre trajet {offre.VilleDepart} → {offre.VilleArrivee}.",
                Type = "NouveauMessage",
                OffreId = offreId,
                DateCreation = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Send real-time SignalR notification to driver
            await _hubContext.Clients.User(offre.UserId).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                contenu = notification.Contenu,
                date = notification.DateCreation.ToString("dd/MM HH:mm"),
                offreId = notification.OffreId
            });

            TempData["Success"] = "Demande de réservation envoyée avec succès !";
            return RedirectToAction("Details", "Offres", new { id = offreId });
        }

        // POST: /Reservations/Accept
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .Include(r => r.Offre)
                .Include(r => r.Passenger)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null) return NotFound();

            if (reservation.Offre?.UserId != user.Id)
            {
                return Forbid();
            }

            if (reservation.Status != "EnAttente")
            {
                TempData["Error"] = "Cette réservation n'est pas en attente.";
                return RedirectToAction("Details", "Offres", new { id = reservation.OffreId });
            }

            reservation.Status = "Acceptee";
            await _context.SaveChangesAsync();

            // Create notification for passenger
            var notification = new Notification
            {
                UserId = reservation.PassengerId,
                Contenu = $"Votre réservation de {reservation.NombrePlaces} place(s) pour le trajet {reservation.Offre.VilleDepart} → {reservation.Offre.VilleArrivee} a été acceptée par {user.Prenom} {user.Nom}.",
                Type = "ReservationAcceptee",
                OffreId = reservation.OffreId,
                DateCreation = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Send real-time SignalR notification to passenger
            await _hubContext.Clients.User(reservation.PassengerId).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                contenu = notification.Contenu,
                date = notification.DateCreation.ToString("dd/MM HH:mm"),
                offreId = notification.OffreId
            });

            TempData["Success"] = "Réservation acceptée.";
            return RedirectToAction("Details", "Offres", new { id = reservation.OffreId });
        }

        // POST: /Reservations/Reject
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .Include(r => r.Offre)
                .Include(r => r.Passenger)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null) return NotFound();

            if (reservation.Offre?.UserId != user.Id)
            {
                return Forbid();
            }

            if (reservation.Status != "EnAttente")
            {
                TempData["Error"] = "Cette réservation n'est pas en attente.";
                return RedirectToAction("Details", "Offres", new { id = reservation.OffreId });
            }

            reservation.Status = "Refusee";

            // Restore seats
            reservation.Offre.NombrePlaces += reservation.NombrePlaces;

            await _context.SaveChangesAsync();

            // Create notification for passenger
            var notification = new Notification
            {
                UserId = reservation.PassengerId,
                Contenu = $"Votre réservation de {reservation.NombrePlaces} place(s) pour le trajet {reservation.Offre.VilleDepart} → {reservation.Offre.VilleArrivee} a été refusée.",
                Type = "ReservationRefusee",
                OffreId = reservation.OffreId,
                DateCreation = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Send real-time SignalR notification to passenger
            await _hubContext.Clients.User(reservation.PassengerId).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                contenu = notification.Contenu,
                date = notification.DateCreation.ToString("dd/MM HH:mm"),
                offreId = notification.OffreId
            });

            TempData["Success"] = "Réservation refusée.";
            return RedirectToAction("Details", "Offres", new { id = reservation.OffreId });
        }

        // POST: /Reservations/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var reservation = await _context.Reservations
                .Include(r => r.Offre)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (reservation == null) return NotFound();

            if (reservation.PassengerId != user.Id)
            {
                return Forbid();
            }

            if (reservation.Status == "Annulee" || reservation.Status == "Refusee")
            {
                TempData["Error"] = "La réservation est déjà annulée ou refusée.";
                return RedirectToAction("MesReservations");
            }

            // Restore seats if it was active
            if (reservation.Status == "EnAttente" || reservation.Status == "Acceptee")
            {
                reservation.Offre!.NombrePlaces += reservation.NombrePlaces;
            }

            reservation.Status = "Annulee";
            await _context.SaveChangesAsync();

            // Notify driver
            var notification = new Notification
            {
                UserId = reservation.Offre!.UserId,
                Contenu = $"{user.Prenom} {user.Nom} a annulé sa réservation de {reservation.NombrePlaces} place(s) pour le trajet {reservation.Offre.VilleDepart} → {reservation.Offre.VilleArrivee}.",
                Type = "NouveauMessage",
                OffreId = reservation.OffreId,
                DateCreation = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Send real-time SignalR notification to driver
            await _hubContext.Clients.User(reservation.Offre.UserId).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                contenu = notification.Contenu,
                date = notification.DateCreation.ToString("dd/MM HH:mm"),
                offreId = notification.OffreId
            });

            TempData["Success"] = "Réservation annulée avec succès.";
            return RedirectToAction("MesReservations");
        }

        // GET: /Reservations/MesReservations
        public async Task<IActionResult> MesReservations()
        {
            var userId = _userManager.GetUserId(User);
            var reservations = await _context.Reservations
                .Include(r => r.Offre)
                    .ThenInclude(o => o!.User)
                .Where(r => r.PassengerId == userId)
                .OrderByDescending(r => r.DateReservation)
                .ToListAsync();

            return View(reservations);
        }
    }
}
