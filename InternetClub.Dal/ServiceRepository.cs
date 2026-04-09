using InternetClub.Core;
using InternetClub.Core.Dtos;
using InternetClub.Core.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Dal;

public class ServiceRepository : IServiceRepository
{
    private readonly DataContext _context;

    public ServiceRepository(DataContext context)
    {
        _context = context;
    }

    public int Add(ServiceDto service)
    {
        _context.Services.Add(service);
        _context.SaveChanges();
        return service.Id;
    }

    public List<ServiceDto> GetAll()
    {
        return _context.Services.AsNoTracking().ToList();
    }

    public ServiceDto GetById(int id)
    {
        var service = _context.Services.AsNoTracking().FirstOrDefault(s => s.Id == id);
        if (service == null)
        {
            throw new KeyNotFoundException($"Usluga s id {id} ne naidena.");
        }

        return service;
    }

    public void Update(ServiceDto service)
    {
        var entity = _context.Services.Find(service.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Usluga s id {service.Id} ne naidena.");
        }

        entity.Title = service.Title;
        entity.PriceMinutes = service.PriceMinutes;
        _context.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var entity = _context.Services.Find(id);
        if (entity != null)
        {
            _context.Services.Remove(entity);
            _context.SaveChanges();
        }
    }
}