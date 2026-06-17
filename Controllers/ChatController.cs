using CovoiturageApp.Data;
using CovoiturageApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CovoiturageApp.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET /Chat/Offre/{offreId}/{destinataireId}
        public async Task<IActionResult> Offre(int offreId, string destinataireId)
        {
            var offre = await _context.Offres.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == offreId);
            if (offre == null) return NotFound();

            var currentUserId = _userManager.GetUserId(User)!;
            var destinataire = await _userManager.FindByIdAsync(destinataireId);
            if (destinataire == null) return NotFound();

            // Load chat history for this offer between these two users
            var history = await _context.ChatMessages
                .Include(m => m.Expediteur)
                .Where(m => m.OffreId == offreId &&
                    ((m.ExpediteurId == currentUserId && m.DestinataireId == destinataireId) ||
                     (m.ExpediteurId == destinataireId && m.DestinataireId == currentUserId)))
                .OrderBy(m => m.DateEnvoi)
                .ToListAsync();

            // Mark unread chat messages as read
            var unreadChatMsgs = history.Where(m => m.DestinataireId == currentUserId && !m.Lu).ToList();
            foreach (var m in unreadChatMsgs) m.Lu = true;

            // Mark unread notifications from this offer as read
            var unreadNotifications = await _context.Notifications
                .Where(n => n.UserId == currentUserId && n.OffreId == offreId && n.Type == "NouveauMessage" && !n.Lu)
                .ToListAsync();
            foreach (var n in unreadNotifications) n.Lu = true;

            await _context.SaveChangesAsync();

            ViewBag.Offre = offre;
            ViewBag.Destinataire = destinataire;
            ViewBag.CurrentUserId = currentUserId;
            ViewBag.History = history;

            return View();
        }

        // GET /Chat/MesConversations
        public async Task<IActionResult> MesConversations()
        {
            var userId = _userManager.GetUserId(User)!;

            var convs = await _context.ChatMessages
                .Include(m => m.Expediteur)
                .Include(m => m.Destinataire)
                .Include(m => m.Offre)
                .Where(m => m.ExpediteurId == userId || m.DestinataireId == userId)
                .OrderByDescending(m => m.DateEnvoi)
                .ToListAsync();

            // Group by offer + other user
            var grouped = convs
                .GroupBy(m => new {
                    m.OffreId,
                    OtherId = m.ExpediteurId == userId ? m.DestinataireId : m.ExpediteurId
                })
                .Select(g => g.First())
                .ToList();

            return View(grouped);
        }
    }
}
