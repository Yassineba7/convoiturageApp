using CovoiturageApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CovoiturageApp.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Offre> Offres { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Offre>()
                .HasOne(o => o.User).WithMany(u => u.Offres)
                .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Message>()
                .HasOne(m => m.Expediteur).WithMany(u => u.MessageEnvoyes)
                .HasForeignKey(m => m.ExpediteurId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Message>()
                .HasOne(m => m.Destinataire).WithMany(u => u.MessageRecus)
                .HasForeignKey(m => m.DestinataireId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Message>()
                .HasOne(m => m.Offre).WithMany(o => o.Messages)
                .HasForeignKey(m => m.OffreId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ChatMessage>()
                .HasOne(m => m.Expediteur).WithMany(u => u.ChatEnvoyes)
                .HasForeignKey(m => m.ExpediteurId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ChatMessage>()
                .HasOne(m => m.Destinataire).WithMany(u => u.ChatRecus)
                .HasForeignKey(m => m.DestinataireId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ChatMessage>()
                .HasOne(m => m.Offre).WithMany(o => o.ChatMessages)
                .HasForeignKey(m => m.OffreId).OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Rating>()
                .HasOne(r => r.RatedUser).WithMany(u => u.RatingsRecus)
                .HasForeignKey(r => r.RatedUserId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Rating>()
                .HasOne(r => r.RaterUser).WithMany(u => u.RatingsDonnes)
                .HasForeignKey(r => r.RaterUserId).OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Rating>()
                .HasOne(r => r.Offre).WithMany(o => o.Ratings)
                .HasForeignKey(r => r.OffreId).OnDelete(DeleteBehavior.Cascade);

            // One rating per user per offer
            builder.Entity<Rating>()
                .HasIndex(r => new { r.RaterUserId, r.OffreId }).IsUnique();

            // Reservation relationships
            builder.Entity<Reservation>()
                .HasOne(r => r.Offre)
                .WithMany(o => o.Reservations)
                .HasForeignKey(r => r.OffreId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Reservation>()
                .HasOne(r => r.Passenger)
                .WithMany(u => u.Reservations)
                .HasForeignKey(r => r.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Notification relationships
            builder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Notification>()
                .HasOne(n => n.Offre)
                .WithMany()
                .HasForeignKey(n => n.OffreId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
