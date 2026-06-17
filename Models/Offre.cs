using System.ComponentModel.DataAnnotations;

namespace CovoiturageApp.Models
{
    public class Offre
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "La ville de départ est obligatoire")]
        [Display(Name = "Ville de départ")]
        public string VilleDepart { get; set; } = string.Empty;

        [Display(Name = "Adresse de départ (optionnel)")]
        public string? AdresseDepart { get; set; }

        [Required(ErrorMessage = "La ville d'arrivée est obligatoire")]
        [Display(Name = "Ville d'arrivée")]
        public string VilleArrivee { get; set; } = string.Empty;

        [Display(Name = "Adresse d'arrivée (optionnel)")]
        public string? AdresseArrivee { get; set; }

        // Google Maps coordinates
        public double? LatDepart { get; set; }
        public double? LngDepart { get; set; }
        public double? LatArrivee { get; set; }
        public double? LngArrivee { get; set; }

        [Required(ErrorMessage = "La date de départ est obligatoire")]
        [Display(Name = "Date et heure de départ")]
        public DateTime DateDepart { get; set; }

        [Required(ErrorMessage = "Le nombre de places est obligatoire")]
        [Range(1, 8, ErrorMessage = "Entre 1 et 8 places")]
        [Display(Name = "Nombre de places")]
        public int NombrePlaces { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Range(0, 5000)]
        [Display(Name = "Prix par place (DT)")]
        public decimal Prix { get; set; }

        [Display(Name = "Remarques")]
        public string? Remarques { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;
        public bool EstActif { get; set; } = true;

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public ICollection<Message> Messages { get; set; } = new List<Message>();
        public ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
