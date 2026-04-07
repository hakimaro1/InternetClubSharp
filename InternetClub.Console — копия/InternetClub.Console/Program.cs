using InternetClub.Bll.Services;
using InternetClub.Core;
using InternetClub.Core.Dtos;
using InternetClub.Dal.Repositories;

namespace InternetClub.UI;

internal class Program
{
    static void Main(string[] args)
    {
        using var db = new DataContext();
        db.Database.EnsureCreated();

        var clientRepo = new ClientRepository(db);
        var serviceRepo = new ServiceRepository(db);
        var stuffRepo = new StuffRepository(db);
        var visitRepo = new VisitRepository(db);

        var clientService = new ClientService(clientRepo);
        var serviceService = new ServiceService(serviceRepo);
        var stuffService = new StuffService(stuffRepo);
        var visitService = new VisitService(visitRepo, db);

        SeedIfEmpty(clientService, serviceService, stuffService, visitService);

        while (true)
        {
            SafeClear();
            Console.WriteLine("InternetClub (EF Core + PostgreSQL)");
            Console.WriteLine("1) Клиенты (CRUD)");
            Console.WriteLine("2) Услуги (CRUD)");
            Console.WriteLine("3) Сотрудники (CRUD)");
            Console.WriteLine("4) Посещения (CRUD)");
            Console.WriteLine("5) Агрегация: клиенты и их посещения сотрудника по ID");
            Console.WriteLine("0) Выход");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1":
                    ClientsMenu(clientService);
                    break;
                case "2":
                    ServicesMenu(serviceService);
                    break;
                case "3":
                    StuffMenu(stuffService);
                    break;
                case "4":
                    VisitsMenu(visitService);
                    break;
                case "5":
                    AggregationMenu(visitService);
                    break;
                case "0":
                    return;
                default:
                    Pause("Неизвестная команда.");
                    break;
            }
        }
    }

    private static void ClientsMenu(ClientService svc)
    {
        while (true)
        {
            SafeClear();
            Console.WriteLine("Клиенты");
            Console.WriteLine("1) Список");
            Console.WriteLine("2) Добавить");
            Console.WriteLine("3) Изменить");
            Console.WriteLine("4) Удалить");
            Console.WriteLine("0) Назад");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1":
                    SafeClear();
                    foreach (var c in svc.GetAll())
                        Console.WriteLine($"{c.Id}: {c.LastName} {c.FirstName} | phone={c.Phone} | email={c.Email} | balance={c.Balance}");
                    Pause();
                    break;
                case "2":
                    SafeClear();
                    var client = new ClientDto
                    {
                        LastName = ReadString("Фамилия"),
                        FirstName = ReadString("Имя"),
                        Phone = ReadString("Телефон"),
                        Email = ReadString("Email"),
                        RegistrationDate = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                        Balance = ReadDecimal("Баланс")
                    };
                    svc.Create(client);
                    Pause($"Создан клиент Id={client.Id}");
                    break;
                case "3":
                    SafeClear();
                    var id = ReadInt("Id клиента");
                    var updated = svc.Update(id, c =>
                    {
                        c.LastName = ReadString("Фамилия", c.LastName);
                        c.FirstName = ReadString("Имя", c.FirstName);
                        c.Phone = ReadString("Телефон", c.Phone);
                        c.Email = ReadString("Email", c.Email);
                        c.Balance = ReadDecimal("Баланс", c.Balance);
                    });
                    Pause(updated is null ? "Клиент не найден." : "Изменено.");
                    break;
                case "4":
                    SafeClear();
                    var delId = ReadInt("Id клиента");
                    Pause(svc.Delete(delId) ? "Удалено." : "Клиент не найден.");
                    break;
                case "0":
                    return;
                default:
                    Pause("Неизвестная команда.");
                    break;
            }
        }
    }

    private static void ServicesMenu(ServiceService svc)
    {
        while (true)
        {
            SafeClear();
            Console.WriteLine("Услуги");
            Console.WriteLine("1) Список");
            Console.WriteLine("2) Добавить");
            Console.WriteLine("3) Изменить");
            Console.WriteLine("4) Удалить");
            Console.WriteLine("0) Назад");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1":
                    SafeClear();
                    foreach (var s in svc.GetAll())
                        Console.WriteLine($"{s.Id}: {s.Title} | priceMinutes={s.PriceMinutes}");
                    Pause();
                    break;
                case "2":
                    SafeClear();
                    var service = new ServiceDto
                    {
                        Title = ReadString("Название"),
                        PriceMinutes = ReadDecimal("Цена за минуту")
                    };
                    svc.Create(service);
                    Pause($"Создана услуга Id={service.Id}");
                    break;
                case "3":
                    SafeClear();
                    var id = ReadInt("Id услуги");
                    var updated = svc.Update(id, s =>
                    {
                        s.Title = ReadString("Название", s.Title);
                        s.PriceMinutes = ReadDecimal("Цена за минуту", s.PriceMinutes);
                    });
                    Pause(updated is null ? "Услуга не найдена." : "Изменено.");
                    break;
                case "4":
                    SafeClear();
                    var delId = ReadInt("Id услуги");
                    Pause(svc.Delete(delId) ? "Удалено." : "Услуга не найдена.");
                    break;
                case "0":
                    return;
                default:
                    Pause("Неизвестная команда.");
                    break;
            }
        }
    }

    private static void StuffMenu(StuffService svc)
    {
        while (true)
        {
            SafeClear();
            Console.WriteLine("Сотрудники");
            Console.WriteLine("1) Список");
            Console.WriteLine("2) Добавить");
            Console.WriteLine("3) Изменить");
            Console.WriteLine("4) Удалить");
            Console.WriteLine("0) Назад");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1":
                    SafeClear();
                    foreach (var s in svc.GetAll())
                        Console.WriteLine($"{s.Id}: {s.FullName} | enum={s.Enum}");
                    Pause();
                    break;
                case "2":
                    SafeClear();
                    var stuff = new StuffDto
                    {
                        FullName = ReadString("ФИО"),
                        Enum = ReadInt("Enum (код должности)")
                    };
                    svc.Create(stuff);
                    Pause($"Создан сотрудник Id={stuff.Id}");
                    break;
                case "3":
                    SafeClear();
                    var id = ReadInt("Id сотрудника");
                    var updated = svc.Update(id, s =>
                    {
                        s.FullName = ReadString("ФИО", s.FullName);
                        s.Enum = ReadInt("Enum (код должности)", s.Enum);
                    });
                    Pause(updated is null ? "Сотрудник не найден." : "Изменено.");
                    break;
                case "4":
                    SafeClear();
                    var delId = ReadInt("Id сотрудника");
                    Pause(svc.Delete(delId) ? "Удалено." : "Сотрудник не найден.");
                    break;
                case "0":
                    return;
                default:
                    Pause("Неизвестная команда.");
                    break;
            }
        }
    }

    private static void VisitsMenu(VisitService svc)
    {
        while (true)
        {
            SafeClear();
            Console.WriteLine("Посещения");
            Console.WriteLine("1) Список");
            Console.WriteLine("2) Добавить");
            Console.WriteLine("3) Изменить");
            Console.WriteLine("4) Удалить");
            Console.WriteLine("0) Назад");
            Console.Write("> ");

            switch (Console.ReadLine())
            {
                case "1":
                    SafeClear();
                    foreach (var v in svc.GetAll())
                        Console.WriteLine($"{v.Id}: client={v.Client?.LastName} {v.Client?.FirstName} | service={v.Service?.Title} | staff={v.Stuff?.FullName} | start={v.StartDateTime:HH\\:mm\\:ss} | duration={v.Duration} | total={v.TotalPrice}");
                    Pause();
                    break;
                case "2":
                    SafeClear();
                    var visit = new VisitDto
                    {
                        ClientId = ReadInt("ClientId"),
                        ServiceId = ReadInt("ServiceId"),
                        StuffId = ReadInt("StuffId"),
                        StartDateTime = ReadTime("StartDateTime (HH:mm)"),
                        Duration = ReadInt("Duration (мин)"),
                    };
                    visit.TotalPrice = ReadDecimal("TotalPrice");
                    svc.Create(visit);
                    Pause($"Создано посещение Id={visit.Id}");
                    break;
                case "3":
                    SafeClear();
                    var id = ReadInt("Id посещения");
                    var updated = svc.Update(id, v =>
                    {
                        v.ClientId = ReadInt("ClientId", v.ClientId);
                        v.ServiceId = ReadInt("ServiceId", v.ServiceId);
                        v.StuffId = ReadInt("StuffId", v.StuffId);
                        v.StartDateTime = ReadTime("StartDateTime (HH:mm)", v.StartDateTime);
                        v.Duration = ReadInt("Duration (мин)", v.Duration);
                        v.TotalPrice = ReadDecimal("TotalPrice", v.TotalPrice);
                    });
                    Pause(updated is null ? "Посещение не найдено." : "Изменено.");
                    break;
                case "4":
                    SafeClear();
                    var delId = ReadInt("Id посещения");
                    Pause(svc.Delete(delId) ? "Удалено." : "Посещение не найдено.");
                    break;
                case "0":
                    return;
                default:
                    Pause("Неизвестная команда.");
                    break;
            }
        }
    }

    private static void AggregationMenu(VisitService svc)
    {
        SafeClear();
        var stuffId = ReadInt("Введите StuffId");
        var result = svc.GetClientVisitsByStuffId(stuffId);
        if (result is null)
        {
            Pause("Сотрудник не найден.");
            return;
        }

        Console.WriteLine($"Сотрудник: {result.StuffName} (Id={result.StuffId})");
        Console.WriteLine($"Всего посещений: {result.TotalVisits}");
        Console.WriteLine($"Выручка: {result.TotalRevenue}");
        Console.WriteLine();

        foreach (var line in result.Lines)
            Console.WriteLine($"{line.ClientId}: {line.ClientName} | visit={line.VisitId} | {line.StartDateTime:HH\\:mm\\:ss} | {line.Duration} min | {line.ServiceTitle} | total={line.TotalPrice}");

        Pause();
    }

    private static void SeedIfEmpty(
        ClientService clients,
        ServiceService services,
        StuffService stuff,
        VisitService visits)
    {
        if (clients.GetAll().Count != 0) return;

        var c1 = clients.Create(new ClientDto { LastName = "Иванов", FirstName = "Иван", Phone = "79990000001", Email = "ivanov@example.com", Balance = 500 });
        var c2 = clients.Create(new ClientDto { LastName = "Петров", FirstName = "Пётр", Phone = "79990000002", Email = "petrov@example.com", Balance = 250 });

        var s1 = services.Create(new ServiceDto { Title = "PC стандарт", PriceMinutes = 2.5m });
        var s2 = services.Create(new ServiceDto { Title = "VIP зона", PriceMinutes = 5m });

        var st1 = stuff.Create(new StuffDto { FullName = "Сидоров С.С.", Enum = 1 });
        var st2 = stuff.Create(new StuffDto { FullName = "Кузнецова А.А.", Enum = 1 });

        visits.Create(new VisitDto { ClientId = c1.Id, ServiceId = s1.Id, StuffId = st1.Id, StartDateTime = TimeOnly.FromDateTime(DateTime.UtcNow.AddHours(-5)), Duration = 60, TotalPrice = 150 });
        visits.Create(new VisitDto { ClientId = c2.Id, ServiceId = s2.Id, StuffId = st1.Id, StartDateTime = TimeOnly.FromDateTime(DateTime.UtcNow.AddHours(-4)), Duration = 30, TotalPrice = 150 });
        visits.Create(new VisitDto { ClientId = c1.Id, ServiceId = s2.Id, StuffId = st2.Id, StartDateTime = TimeOnly.FromDateTime(DateTime.UtcNow.AddHours(-3)), Duration = 45, TotalPrice = 225 });
    }

    private static void Pause(string? message = null)
    {
        if (!string.IsNullOrWhiteSpace(message))
            Console.WriteLine(message);
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter...");
        Console.ReadLine();
    }

    private static void SafeClear()
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // В некоторых окружениях (например, без привязанной консоли) очистка буфера недоступна.
        }
    }

    private static string ReadString(string label, string? defaultValue = null)
    {
        Console.Write($"{label}{(defaultValue is null ? "" : $" [{defaultValue}]")}: ");
        var input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input) && defaultValue is not null)
            return defaultValue;
        return input?.Trim() ?? string.Empty;
    }

    private static int ReadInt(string label, int? defaultValue = null)
    {
        while (true)
        {
            Console.Write($"{label}{(defaultValue is null ? "" : $" [{defaultValue}]")}: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) && defaultValue is not null)
                return defaultValue.Value;
            if (int.TryParse(input, out var val))
                return val;
            Console.WriteLine("Введите целое число.");
        }
    }

    private static decimal ReadDecimal(string label, decimal? defaultValue = null)
    {
        while (true)
        {
            Console.Write($"{label}{(defaultValue is null ? "" : $" [{defaultValue}]")}: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) && defaultValue is not null)
                return defaultValue.Value;
            if (decimal.TryParse(input, out var val))
                return val;
            Console.WriteLine("Введите число.");
        }
    }

    private static TimeOnly ReadTime(string label, TimeOnly? defaultValue = null)
    {
        while (true)
        {
            Console.Write($"{label}{(defaultValue is null ? "" : $" [{defaultValue:HH\\:mm}]")}: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) && defaultValue is not null)
                return defaultValue.Value;

            if (TimeOnly.TryParse(input, out var val))
                return val;

            Console.WriteLine("Введите время в формате HH:mm (например 09:30).");
        }
    }
}
