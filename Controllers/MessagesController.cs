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
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IHubContext<ChatHub> _hubContext;

        public MessagesController(AppDbContext context, UserManager<ApplicationUser> userManager, IHubContext<ChatHub> hubContext)
        {
            _context = context;
            _userManager = userManager;
            _hubContext = hubContext;
        }

        // ── POST /Messages/Envoyer (depuis la page détail d'une offre) ─────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Envoyer(int offreId, string contenu)
        {
            var offre = await _context.Offres
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == offreId);

            if (offre == null) return NotFound();

            var expediteurId = _userManager.GetUserId(User)!;

            if (expediteurId == offre.UserId)
            {
                TempData["Error"] = "Vous ne pouvez pas vous envoyer un message.";
                return RedirectToAction("Details", "Offres", new { id = offreId });
            }

            var message = new Message
            {
                Contenu = contenu,
                ExpediteurId = expediteurId,
                DestinataireId = offre.UserId,
                OffreId = offreId,
                DateEnvoi = DateTime.Now
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // Create and save database notification
            var expediteur = await _userManager.FindByIdAsync(expediteurId);
            var notification = new Notification
            {
                UserId = offre.UserId,
                Contenu = $"Vous avez reçu un nouveau message de {expediteur?.Prenom} {expediteur?.Nom} à propos du trajet {offre.VilleDepart} → {offre.VilleArrivee}.",
                Type = "NouveauMessage",
                OffreId = offreId,
                DateCreation = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Push SignalR notification
            await _hubContext.Clients.User(offre.UserId).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                contenu = notification.Contenu,
                date = notification.DateCreation.ToString("dd/MM HH:mm"),
                offreId = notification.OffreId
            });

            TempData["Success"] = "Message envoyé avec succès !";
            return RedirectToAction("Details", "Offres", new { id = offreId });
        }

        // ── POST /Messages/Repondre (depuis la boîte de réception) ────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Repondre(int messageOriginalId, string contenu)
        {
            // Charger le message original pour savoir à qui répondre et sur quelle offre
            var messageOriginal = await _context.Messages
                .Include(m => m.Offre)
                .FirstOrDefaultAsync(m => m.Id == messageOriginalId);

            if (messageOriginal == null) return NotFound();

            var expediteurId = _userManager.GetUserId(User)!;

            // La réponse va à l'expéditeur du message original
            var reponse = new Message
            {
                Contenu = contenu,
                ExpediteurId = expediteurId,
                DestinataireId = messageOriginal.ExpediteurId,
                OffreId = messageOriginal.OffreId,
                DateEnvoi = DateTime.Now
            };

            _context.Messages.Add(reponse);
            await _context.SaveChangesAsync();

            // Create and save database notification
            var expediteur = await _userManager.FindByIdAsync(expediteurId);
            var notification = new Notification
            {
                UserId = messageOriginal.ExpediteurId,
                Contenu = $"Vous avez reçu une réponse de {expediteur?.Prenom} {expediteur?.Nom} pour le trajet {messageOriginal.Offre?.VilleDepart} → {messageOriginal.Offre?.VilleArrivee}.",
                Type = "NouveauMessage",
                OffreId = messageOriginal.OffreId,
                DateCreation = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Push SignalR notification
            await _hubContext.Clients.User(messageOriginal.ExpediteurId).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                contenu = notification.Contenu,
                date = notification.DateCreation.ToString("dd/MM HH:mm"),
                offreId = notification.OffreId
            });

            TempData["Success"] = "Réponse envoyée avec succès !";
            return RedirectToAction(nameof(Boite));
        }

        // ── GET /Messages/Boite ────────────────────────────────────────────────
        public async Task<IActionResult> Boite()
        {
            var userId = _userManager.GetUserId(User);

            var messages = await _context.Messages
                .Include(m => m.Expediteur)
                .Include(m => m.Offre)
                .Where(m => m.DestinataireId == userId)
                .OrderByDescending(m => m.DateEnvoi)
                .ToListAsync();

            // Marquer comme lus
            var nonLus = messages.Where(m => !m.Lu).ToList();
            nonLus.ForEach(m => m.Lu = true);
            await _context.SaveChangesAsync();

            return View(messages);
        }

        // ── GET /Messages/Envoyes ──────────────────────────────────────────────
        public async Task<IActionResult> Envoyes()
        {
            var userId = _userManager.GetUserId(User);

            var messages = await _context.Messages
                .Include(m => m.Destinataire)
                .Include(m => m.Offre)
                .Where(m => m.ExpediteurId == userId)
                .OrderByDescending(m => m.DateEnvoi)
                .ToListAsync();

            return View(messages);
        }
    }
}
