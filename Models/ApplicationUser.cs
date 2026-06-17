using Microsoft.AspNetCore.Identity;

namespace CovoiturageApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Prenom { get; set; } = string.Empty;
        public string Nom { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public DateTime DateInscription { get; set; } = DateTime.Now;

        public string? Biography { get; set; }
        public int? Experience { get; set; }

        // Navigation
        public ICollection<Offre> Offres { get; set; } = new List<Offre>();
        public ICollection<Message> MessageEnvoyes { get; set; } = new List<Message>();
        public ICollection<Message> MessageRecus { get; set; } = new List<Message>();
        public ICollection<ChatMessage> ChatEnvoyes { get; set; } = new List<ChatMessage>();
        public ICollection<ChatMessage> ChatRecus { get; set; } = new List<ChatMessage>();
        public ICollection<Rating> RatingsRecus { get; set; } = new List<Rating>();
        public ICollection<Rating> RatingsDonnes { get; set; } = new List<Rating>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        // Computed helpers (not mapped)
        public double AverageRating => RatingsRecus.Any() ? RatingsRecus.Average(r => r.Stars) : 0;
        public int TotalRatings => RatingsRecus.Count;
    }
}
