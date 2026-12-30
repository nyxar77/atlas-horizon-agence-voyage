using AgenceVoyage.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgenceVoyage.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Partenaire> Partenaires => Set<Partenaire>();
    public DbSet<OffreVoyage> OffresVoyages => Set<OffreVoyage>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<Paiement> Paiements => Set<Paiement>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Client>()
            .HasIndex(c => c.Email)
            .IsUnique();

        builder.Entity<Reservation>()
            .HasIndex(r => r.Reference)
            .IsUnique();

        builder.Entity<Paiement>()
            .HasIndex(p => p.Reference)
            .IsUnique();

        builder.Entity<OffreVoyage>()
            .HasOne(o => o.Partenaire)
            .WithMany(p => p.Offres)
            .HasForeignKey(o => o.PartenaireId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservation>()
            .HasOne(r => r.Client)
            .WithMany(c => c.Reservations)
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Reservation>()
            .HasOne(r => r.OffreVoyage)
            .WithMany(o => o.Reservations)
            .HasForeignKey(r => r.OffreVoyageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Paiement>()
            .HasOne(p => p.Reservation)
            .WithMany(r => r.Paiements)
            .HasForeignKey(p => p.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Client>()
            .HasOne(c => c.ApplicationUser)
            .WithMany()
            .HasForeignKey(c => c.ApplicationUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
