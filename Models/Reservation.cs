using System;
using System.ComponentModel.DataAnnotations;

namespace CovoiturageApp.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int OffreId { get; set; }
        public Offre? Offre { get; set; }

        public string PassengerId { get; set; } = string.Empty;
        public ApplicationUser? Passenger { get; set; }

        [Required(ErrorMessage = "Le nombre de places est obligatoire")]
        [Range(1, 8, ErrorMessage = "Le nombre de places doit être entre 1 et 8")]
        [Display(Name = "Nombre de places")]
        public int NombrePlaces { get; set; }

        public string Status { get; set; } = "EnAttente"; // "EnAttente", "Acceptee", "Refusee", "Annulee"

        public DateTime DateReservation { get; set; } = DateTime.Now;
    }
}
