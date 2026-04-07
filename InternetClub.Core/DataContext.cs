using Microsoft.EntityFrameworkCore;
using InternetClub.Core.Dtos;

namespace IntrnetClub.Core
{
    public class DataContext : DbContext
    {
        public DbSet<ClientDto> Clients { get; set; }

        public DbSet<ServiceDto> Services { get; set; }

        public DbSet<StuffDto> Stuff { get; set; }

        public DbSet<VisitDto> Visits { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=localhost;Port=5432;User Id=postgres;Password=1; Database=MyInternetClub25;";
            optionsBuilder.UseNpgsql(connectionString);
        }

    

    }
}