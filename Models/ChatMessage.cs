using System.ComponentModel.DataAnnotations;

namespace CovoiturageApp.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Contenu { get; set; } = string.Empty;

        public DateTime DateEnvoi { get; set; } = DateTime.Now;

        public bool Lu { get; set; } = false;

        public string ExpediteurId { get; set; } = string.Empty;
        public ApplicationUser? Expediteur { get; set; }

        public string DestinataireId { get; set; } = string.Empty;
        public ApplicationUser? Destinataire { get; set; }

        public int OffreId { get; set; }
        public Offre? Offre { get; set; }
    }
}
