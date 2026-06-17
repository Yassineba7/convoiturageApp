using System.ComponentModel.DataAnnotations;

namespace CovoiturageApp.Models
{
    public class Message
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le message est obligatoire")]
        [Display(Name = "Message")]
        public string Contenu { get; set; } = string.Empty;

        public DateTime DateEnvoi { get; set; } = DateTime.Now;

        public bool Lu { get; set; } = false;

        // FK
        public string ExpediteurId { get; set; } = string.Empty;
        public ApplicationUser? Expediteur { get; set; }

        public string DestinataireId { get; set; } = string.Empty;
        public ApplicationUser? Destinataire { get; set; }

        public int OffreId { get; set; }
        public Offre? Offre { get; set; }
    }
}
