using InternetClub.Core.Dtos;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Core;

public class DataContext : DbContext
{
    public DbSet<ClientDto> Clients { get; set; }

    public DbSet<ServiceDto> Services { get; set; }

    public DbSet<StuffDto> Stuff { get; set; }

    public DbSet<VisitDto> Visits { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connectionString = "Server=localhost;Port=5432;User Id=postgres;Password=1; Database=MyInternetClub_2.09.04.26;";
        optionsBuilder.UseNpgsql(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<VisitDto>(entity =>
        {
            entity.HasOne(v => v.Client)
                .WithMany(c => c.Visits)
                .HasForeignKey(v => v.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.Service)
                .WithMany(s => s.Visits)
                .HasForeignKey(v => v.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(v => v.Stuff)
                .WithMany(st => st.Visits)
                .HasForeignKey(v => v.StuffId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}