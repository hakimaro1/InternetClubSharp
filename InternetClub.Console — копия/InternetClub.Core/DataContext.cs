using Microsoft.EntityFrameworkCore;
using InternetClub.Core.Dtos;
using System;

namespace InternetClub.Core
{
    public class DataContext : DbContext
    {
        public DbSet<ClientDto> Clients { get; set; }

        public DbSet<ServiceDto> Services { get; set; }

        public DbSet<StuffDto> Stuff { get; set; }

        public DbSet<VisitDto> Visits { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // PostgreSQL (InternetClub13). Можно переопределить через переменную окружения:
            // INTERNETCLUB_CONNECTION="Server=...;Port=...;User Id=...;Password=...;Database=InternetClub13;"
            var connectionString =
                Environment.GetEnvironmentVariable("INTERNETCLUB_CONNECTION")
                ?? "Server=localhost;Port=5432;User Id=postgres;Password=1;Database=InternetClub13;";

            optionsBuilder.UseNpgsql(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ClientDto>(e =>
            {
                e.ToTable("Clients");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("ClientID");
                e.Property(x => x.LastName).HasColumnName("LastName");
                e.Property(x => x.FirstName).HasColumnName("FerstName");
                e.Property(x => x.Phone).HasColumnName("Phone");
                e.Property(x => x.Email).HasColumnName("Email");
                e.Property(x => x.RegistrationDate).HasColumnName("RegistrationDate").HasConversion<int>();
                e.Property(x => x.Balance).HasColumnName("Balance").HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<ServiceDto>(e =>
            {
                e.ToTable("Services");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("ServiceID");
                e.Property(x => x.Title).HasColumnName("Title");
                e.Property(x => x.PriceMinutes).HasColumnName("PriceMinutes").HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<StuffDto>(e =>
            {
                e.ToTable("Staff");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("StaffID");
                e.Property(x => x.FullName).HasColumnName("FullName");
                e.Property(x => x.Enum).HasColumnName("Enum");
            });

            modelBuilder.Entity<VisitDto>(e =>
            {
                e.ToTable("Visits");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasColumnName("VisitID");
                e.Property(x => x.ClientId).HasColumnName("ClientID");
                e.Property(x => x.ServiceId).HasColumnName("ServiceID");
                e.Property(x => x.StuffId).HasColumnName("StaffID");
                e.Property(x => x.StartDateTime).HasColumnName("StartDateTime").HasColumnType("time");
                e.Property(x => x.Duration).HasColumnName("Duration");
                e.Property(x => x.TotalPrice).HasColumnName("TotalPrice").HasColumnType("decimal(18,2)");

                e.HasOne(v => v.Client)
                    .WithMany(c => c.Visits)
                    .HasForeignKey(v => v.ClientId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(v => v.Service)
                    .WithMany(s => s.Visits)
                    .HasForeignKey(v => v.ServiceId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(v => v.Stuff)
                    .WithMany(s => s.Visits)
                    .HasForeignKey(v => v.StuffId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            base.OnModelCreating(modelBuilder);
        }

    }
}