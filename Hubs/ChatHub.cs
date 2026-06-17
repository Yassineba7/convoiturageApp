using CovoiturageApp.Data;
using CovoiturageApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace CovoiturageApp.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatHub(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task JoinRoom(string roomId)
            => await Groups.AddToGroupAsync(Context.ConnectionId, roomId);

        public async Task LeaveRoom(string roomId)
            => await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);

        public async Task SendMessage(int offreId, string destinataireId, string contenu)
        {
            var user = await _userManager.GetUserAsync(Context.User!);
            if (user == null || string.IsNullOrWhiteSpace(contenu)) return;

            var chatMsg = new ChatMessage
            {
                Contenu = contenu.Trim(),
                ExpediteurId = user.Id,
                DestinataireId = destinataireId,
                OffreId = offreId,
                DateEnvoi = DateTime.Now
            };

            _context.ChatMessages.Add(chatMsg);
            await _context.SaveChangesAsync();

            // Create notification for recipient
            var offre = await _context.Offres.FindAsync(offreId);
            var notification = new Notification
            {
                UserId = destinataireId,
                Contenu = $"Nouveau message de {user.Prenom} {user.Nom} pour le trajet {offre?.VilleDepart} → {offre?.VilleArrivee}.",
                Type = "NouveauMessage",
                OffreId = offreId,
                DateCreation = DateTime.Now
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Push SignalR notification to the recipient user
            await Clients.User(destinataireId).SendAsync("ReceiveNotification", new
            {
                id = notification.Id,
                contenu = notification.Contenu,
                date = notification.DateCreation.ToString("dd/MM HH:mm"),
                offreId = notification.OffreId
            });

            var roomId = $"offre-{offreId}";
            await Clients.Group(roomId).SendAsync("ReceiveMessage", new
            {
                id = chatMsg.Id,
                contenu = chatMsg.Contenu,
                dateEnvoi = chatMsg.DateEnvoi.ToString("HH:mm"),
                expediteurId = user.Id,
                expediteurNom = $"{user.Prenom} {user.Nom}",
                expediteurInitiales = $"{user.Prenom[0]}{user.Nom[0]}".ToUpper()
            });
        }

        public async Task Typing(int offreId, bool isTyping)
        {
            var user = await _userManager.GetUserAsync(Context.User!);
            if (user == null) return;
            await Clients.OthersInGroup($"offre-{offreId}").SendAsync("UserTyping", new
            {
                userId = user.Id,
                nom = user.Prenom,
                isTyping
            });
        }
    }
}
