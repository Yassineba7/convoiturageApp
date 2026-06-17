using System;
using System.ComponentModel.DataAnnotations;

namespace CovoiturageApp.Models
{
    public class Notification
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required]
        public string Contenu { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public bool Lu { get; set; } = false;

        public string Type { get; set; } = string.Empty; // "ReservationAcceptee", "ReservationRefusee", "NouveauMessage", "OffreModifiee"

        public int? OffreId { get; set; }
        public Offre? Offre { get; set; }
    }
}
