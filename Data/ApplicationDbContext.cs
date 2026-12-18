using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using veteriner_klinik_sistemi.Models.Entities;
using veteriner_klinik_sistemi.Models.Identity;

namespace veteriner_klinik_sistemi.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pet> Pets => Set<Pet>();
    public DbSet<Veterinarian> Veterinarians => Set<Veterinarian>();
    public DbSet<VeterinaryService> VeterinaryServices => Set<VeterinaryService>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<VaccineRecord> VaccineRecords => Set<VaccineRecord>();
    public DbSet<VeterinarianWorkingHour> VeterinarianWorkingHours
    => Set<VeterinarianWorkingHour>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Pet>()
            .HasOne(p => p.Owner)
            .WithMany(u => u.Pets)
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Veterinarian>()
            .HasOne(v => v.User)
            .WithMany()
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Veterinarian>()
            .HasIndex(v => v.UserId)
            .IsUnique();

        builder.Entity<Appointment>()
            .HasOne(a => a.Pet)
            .WithMany()
            .HasForeignKey(a => a.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Appointment>()
            .HasOne(a => a.Veterinarian)
            .WithMany()
            .HasForeignKey(a => a.VeterinarianId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Appointment>()
            .HasOne(a => a.VeterinaryService)
            .WithMany(s => s.Appointments)
            .HasForeignKey(a => a.VeterinaryServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<VaccineRecord>()
            .HasOne(v => v.Pet)
            .WithMany()
            .HasForeignKey(v => v.PetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<VeterinaryService>()
            .Property(s => s.Price)
            .HasPrecision(10, 2);

        builder.Entity<VeterinarianWorkingHour>()
        .HasOne(w => w.Veterinarian)
        .WithMany(v => v.WorkingHours)
        .HasForeignKey(w => w.VeterinarianId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<VeterinarianWorkingHour>()
        .HasIndex(w => new { w.VeterinarianId, w.DayOfWeek })
        .IsUnique();
    }
}