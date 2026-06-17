using System.ComponentModel.DataAnnotations;

namespace CovoiturageApp.Models
{
    public class Rating
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Stars { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;

        // The user being rated
        public string RatedUserId { get; set; } = string.Empty;
        public ApplicationUser? RatedUser { get; set; }

        // The user giving the rating
        public string RaterUserId { get; set; } = string.Empty;
        public ApplicationUser? RaterUser { get; set; }

        // Linked to a specific offer
        public int OffreId { get; set; }
        public Offre? Offre { get; set; }
    }
}
