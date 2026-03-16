using Microsoft.EntityFrameworkCore;
using Appointment.Models;
using Microsoft.EntityFrameworkCore;

namespace Appointment.Data;

public class AppointmentDbContext : DbContext
{
    public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppointmentItem> Appointments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppointmentItem>(entity =>
        {
            entity.ToTable("Appointments");
            
            entity.HasKey(a => a.Id);
            
            entity.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            entity.Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.Description)
                .HasMaxLength(500);

            entity.Property(a => a.AppointmentDate)
                .IsRequired();

            entity.Property(a => a.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
