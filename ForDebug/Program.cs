using InternetClub.Core;   
using InternetClub.Core.Dtos;
using Microsoft.EntityFrameworkCore;

namespace ForDebug
{
    public class Program
    {
        static void Main(string[] args)
        {
            DataContext dataContext = new DataContext();

            dataContext.Database.EnsureCreated();

            if (!dataContext.Clients.AsNoTracking().Any())
            {
                dataContext.Clients.AddRange(
                    new ClientDto
                    {
                        LastName = "Иванов",
                        FirstName = "Иван",
                        Phone = "+7 900 100-10-01",
                        Email = "ivan.ivanov@example.com",
                        RegistrationDate = 20260401,
                        Balance = 500m
                    },
                    new ClientDto
                    {
                        LastName = "Петрова",
                        FirstName = "Анна",
                        Phone = "+7 900 100-10-02",
                        Email = "anna.petrova@example.com",
                        RegistrationDate = 20260402,
                        Balance = 0m
                    },
                    new ClientDto
                    {
                        LastName = "Сидоров",
                        FirstName = "Максим",
                        Phone = "+7 900 100-10-03",
                        Email = "maxim.sidorov@example.com",
                        RegistrationDate = 20260403,
                        Balance = 150m
                    },
                    new ClientDto
                    {
                        LastName = "Смирнова",
                        FirstName = "Екатерина",
                        Phone = "+7 900 100-10-04",
                        Email = "ekaterina.smirnova@example.com",
                        RegistrationDate = 20260404,
                        Balance = 1200m
                    },
                    new ClientDto
                    {
                        LastName = "Кузнецов",
                        FirstName = "Дмитрий",
                        Phone = "+7 900 100-10-05",
                        Email = "dmitry.kuznetsov@example.com",
                        RegistrationDate = 20260405,
                        Balance = 300m
                    },
                    new ClientDto
                    {
                        LastName = "Орлова",
                        FirstName = "Мария",
                        Phone = "+7 900 100-10-06",
                        Email = "maria.orlova@example.com",
                        RegistrationDate = 20260406,
                        Balance = 50m
                    }
                );
            }

            if (!dataContext.Stuff.AsNoTracking().Any())
            {
                dataContext.Stuff.AddRange(
                    new StuffDto { FullName = "Ковалёв Сергей Андреевич", Enum = 1 },
                    new StuffDto { FullName = "Николаева Ольга Викторовна", Enum = 2 },
                    new StuffDto { FullName = "Громов Павел Ильич", Enum = 3 }
                );
            }

            if (!dataContext.Services.AsNoTracking().Any())
            {
                dataContext.Services.AddRange(
                    new ServiceDto { Title = "PC (обычный)", PriceMinutes = 2.5m },
                    new ServiceDto { Title = "PC (VIP)", PriceMinutes = 4.0m },
                    new ServiceDto { Title = "Печать/скан", PriceMinutes = 1.0m }
                );
            }

            dataContext.SaveChanges();

            if (!dataContext.Visits.AsNoTracking().Any())
            {
                var clients = dataContext.Clients.AsNoTracking().OrderBy(c => c.Id).Take(6).ToList();
                var staff = dataContext.Stuff.AsNoTracking().OrderBy(s => s.Id).Take(3).ToList();
                var services = dataContext.Services.AsNoTracking().OrderBy(s => s.Id).Take(3).ToList();

                if (clients.Count >= 1 && staff.Count >= 1 && services.Count >= 1)
                {
                    VisitDto V(int clientIndex, int staffIndex, int serviceIndex, int hour, int minute, int durationMinutes)
                    {
                        var service = services[serviceIndex];
                        return new VisitDto
                        {
                            ClientId = clients[clientIndex].Id,
                            StuffId = staff[staffIndex].Id,
                            ServiceId = service.Id,
                            StartDateTime = new TimeOnly(hour, minute),
                            Duration = durationMinutes,
                            TotalPrice = durationMinutes * service.PriceMinutes
                        };
                    }

                    dataContext.Visits.AddRange(
                        V(0, 0, 0, 10, 0, 60),
                        V(1, 1, 1, 11, 30, 45),
                        V(2, 2, 0, 12, 15, 90),
                        V(3, 0, 2, 13, 0, 20),
                        V(4, 1, 1, 14, 10, 120),
                        V(5, 2, 0, 15, 45, 30)
                    );
                }

                dataContext.SaveChanges();
            }
        }
    }
}