using InternetClub.Core;
using InternetClub.Core.Dtos;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ForDebug
{
    public class Program
    {
        static void Main(string[] args)
        {
            EnsureDatabaseExists();

            using var dataContext = new DataContext();

            // Для приведения схемы к актуальной модели пересоздаём базу (только для отладки).
            dataContext.Database.EnsureDeleted();
            dataContext.Database.EnsureCreated();

            Seed(dataContext);

            // Пример корректного добавления Visit:
            // VisitDto.Client имеет тип ClientDto, поэтому нельзя делать Client = "".
            var client = dataContext.Clients.AsNoTracking().OrderBy(x => x.Id).First();
            var service = dataContext.Services.AsNoTracking().OrderBy(x => x.Id).First();
            var stuff = dataContext.Stuff.AsNoTracking().OrderBy(x => x.Id).First();

            dataContext.Visits.Add(new VisitDto
            {
                ClientId = client.Id,
                ServiceId = service.Id,
                StuffId = stuff.Id,
                StartDateTime = TimeOnly.FromDateTime(DateTime.UtcNow),
                Duration = 30,
                TotalPrice = service.PriceMinutes * 30
            });
            dataContext.SaveChanges();

            PrintAll(dataContext);
        }

        private static void EnsureDatabaseExists()
        {
            var targetDb = "InternetClub13";

            var adminConnectionString =
                Environment.GetEnvironmentVariable("INTERNETCLUB_ADMIN_CONNECTION")
                ?? "Server=localhost;Port=5432;User Id=postgres;Password=1;Database=postgres;";

            using var conn = new NpgsqlConnection(adminConnectionString);
            conn.Open();

            using var existsCmd = new NpgsqlCommand("SELECT 1 FROM pg_database WHERE datname = @name", conn);
            existsCmd.Parameters.AddWithValue("name", targetDb);
            var exists = existsCmd.ExecuteScalar() is not null;
            if (exists)
            {
                Console.WriteLine($"DB: {targetDb} уже существует.");
                return;
            }

            // CREATE DATABASE нельзя параметризовать имя, экранируем двойными кавычками.
            var quoted = "\"" + targetDb.Replace("\"", "\"\"") + "\"";
            using var createCmd = new NpgsqlCommand($"CREATE DATABASE {quoted}", conn);
            createCmd.ExecuteNonQuery();
            Console.WriteLine($"DB: создана база данных {targetDb}.");
        }

        private static void PrintAll(DataContext db)
        {
            Console.WriteLine();
            Console.WriteLine("=== Clients ===");
            foreach (var c in db.Clients.AsNoTracking().OrderBy(x => x.Id))
            {
                Console.WriteLine(
                    $"{c.Id}: {c.LastName} {c.FirstName} | phone={c.Phone} | email={c.Email} | reg={c.RegistrationDate} | balance={c.Balance}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Staff ===");
            foreach (var s in db.Stuff.AsNoTracking().OrderBy(x => x.Id))
            {
                Console.WriteLine($"{s.Id}: {s.FullName} | enum={s.Enum}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Services ===");
            foreach (var s in db.Services.AsNoTracking().OrderBy(x => x.Id))
            {
                Console.WriteLine($"{s.Id}: {s.Title} | priceMinutes={s.PriceMinutes}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Visits ===");
            var visits = db.Visits
                .AsNoTracking()
                .Include(v => v.Client)
                .Include(v => v.Service)
                .Include(v => v.Stuff)
                .OrderBy(v => v.Id)
                .ToList();

            foreach (var v in visits)
            {
                var clientName = v.Client is null ? "?" : $"{v.Client.LastName} {v.Client.FirstName}".Trim();
                var serviceTitle = v.Service?.Title ?? "?";
                var stuffName = v.Stuff?.FullName ?? "?";

                Console.WriteLine(
                    $"{v.Id}: client={clientName} (ClientId={v.ClientId}) | service={serviceTitle} (ServiceId={v.ServiceId}) | staff={stuffName} (StaffId={v.StuffId}) | start={v.StartDateTime:HH\\:mm\\:ss} | duration={v.Duration} | total={v.TotalPrice}");
            }

            Console.WriteLine();
            Console.WriteLine("Готово. Нажмите Enter для выхода...");
            Console.ReadLine();
        }

        private static void Seed(DataContext db)
        {
            // Если уже есть данные — ничего не трогаем.
            if (db.Clients.AsNoTracking().Any() || db.Stuff.AsNoTracking().Any() || db.Services.AsNoTracking().Any())
            {
                Console.WriteLine("Seed: данные уже есть, пропускаю.");
                return;
            }

            var now = DateTime.UtcNow;
            var baseTime = TimeOnly.FromDateTime(now);

            var clients = new List<ClientDto>
            {
                new() { LastName = "Иванов",  FirstName = "Иван",   Phone = "79000000001", Email = "ivanov1@mail.ru",  RegistrationDate = (int)DateTimeOffset.UtcNow.AddDays(-50).ToUnixTimeSeconds(), Balance = 500m },
                new() { LastName = "Петров",  FirstName = "Пётр",   Phone = "79000000002", Email = "petrov2@mail.ru",  RegistrationDate = (int)DateTimeOffset.UtcNow.AddDays(-40).ToUnixTimeSeconds(), Balance = 250m },
                new() { LastName = "Сидорова",FirstName = "Анна",   Phone = "79000000003", Email = "sidorova3@mail.ru",RegistrationDate = (int)DateTimeOffset.UtcNow.AddDays(-35).ToUnixTimeSeconds(), Balance = 1200m },
                new() { LastName = "Кузнецов",FirstName = "Алексей",Phone = "79000000004", Email = "kuznetsov4@mail.ru",RegistrationDate = (int)DateTimeOffset.UtcNow.AddDays(-20).ToUnixTimeSeconds(), Balance = 0m },
                new() { LastName = "Смирнова",FirstName = "Ольга",  Phone = "79000000005", Email = "smirnova5@mail.ru",RegistrationDate = (int)DateTimeOffset.UtcNow.AddDays(-10).ToUnixTimeSeconds(), Balance = 75m },
                new() { LastName = "Волков",  FirstName = "Максим", Phone = "79000000006", Email = "volkov6@mail.ru",  RegistrationDate = (int)DateTimeOffset.UtcNow.AddDays(-5).ToUnixTimeSeconds(),  Balance = 999m },
            };

            var staff = new List<StuffDto>
            {
                new() { FullName = "Сидоров С.С.", Enum = 1 },
                new() { FullName = "Кузнецова А.А.", Enum = 1 },
            };

            var services = new List<ServiceDto>
            {
                new() { Title = "PC Стандарт", PriceMinutes = 2.50m },
                new() { Title = "VIP",         PriceMinutes = 5.00m },
            };

            db.Clients.AddRange(clients);
            db.Stuff.AddRange(staff);
            db.Services.AddRange(services);
            db.SaveChanges();

            // Посещения (Visits): привязка к Client/Service/Staff + даты + TotalPrice.
            var visits = new List<VisitDto>
            {
                MakeVisit(clients[0], services[0], staff[0], baseTime.AddMinutes(0),  60),
                MakeVisit(clients[1], services[1], staff[0], baseTime.AddMinutes(15), 90),
                MakeVisit(clients[2], services[0], staff[1], baseTime.AddMinutes(30), 30),
                MakeVisit(clients[3], services[1], staff[1], baseTime.AddMinutes(45), 120),
                MakeVisit(clients[4], services[0], staff[1], baseTime.AddMinutes(60), 45),
                MakeVisit(clients[5], services[1], staff[0], baseTime.AddMinutes(75), 60),
                MakeVisit(clients[0], services[1], staff[0], baseTime.AddMinutes(90), 30),
                MakeVisit(clients[2], services[0], staff[1], baseTime.AddMinutes(105), 75),
            };

            db.Visits.AddRange(visits);
            db.SaveChanges();

            Console.WriteLine("Seed: добавлено 6 клиентов, 2 сотрудника, 2 услуги и 8 посещений.");
        }

        private static VisitDto MakeVisit(ClientDto client, ServiceDto service, StuffDto stuff, TimeOnly startTime, int durationMinutes)
        {
            return new VisitDto
            {
                ClientId = client.Id,
                ServiceId = service.Id,
                StuffId = stuff.Id,
                StartDateTime = startTime,
                Duration = durationMinutes,
                TotalPrice = service.PriceMinutes * durationMinutes
            };
        }
    }
}
