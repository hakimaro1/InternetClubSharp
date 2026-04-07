using InternetClub.Core.Dtos;
using InternetClub.Core.IRepositories;
using IntrnetClub.Core;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Dal;

public sealed class VisitsRepository : IVisitsRepository
{
    private readonly DataContext _context;

    public VisitsRepository(DataContext context)
    {
        _context = context;
    }

    public int Add(VisitDto visit)
    {
        _context.Visits.Add(visit);
        _context.SaveChanges();
        return visit.Id;
    }

    public List<VisitDto> GetAll()
    {
        return _context.Visits.AsNoTracking().ToList();
    }

    public VisitDto GetById(int id)
    {
        var visit = _context.Visits.AsNoTracking().FirstOrDefault(v => v.Id == id);
        if (visit == null)
        {
            throw new KeyNotFoundException($"Посещение с id {id} не найдено.");
        }

        return visit;
    }

    public void Update(VisitDto visit)
    {
        _context.Visits.Update(visit);
        _context.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var entity = _context.Visits.Find(id);
        if (entity != null)
        {
            _context.Visits.Remove(entity);
            _context.SaveChanges();
        }
    }
}

public sealed class ClientRepository
{
    private readonly DataContext _context;

    public ClientRepository(DataContext context)
    {
        _context = context;
    }

    public int Add(ClientDto client)
    {
        _context.Clients.Add(client);
        _context.SaveChanges();
        return client.Id;
    }

    public List<ClientDto> GetAll()
    {
        return _context.Clients.AsNoTracking().ToList();
    }

    public ClientDto GetById(int id)
    {
        var client = _context.Clients.AsNoTracking().FirstOrDefault(c => c.Id == id);
        if (client == null)
        {
            throw new KeyNotFoundException($"Клиент с id {id} не найден.");
        }

        return client;
    }

    public void Update(ClientDto client)
    {
        _context.Clients.Update(client);
        _context.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var entity = _context.Clients.Find(id);
        if (entity != null)
        {
            _context.Clients.Remove(entity);
            _context.SaveChanges();
        }
    }
}

public sealed class ServiceRepository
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
            throw new KeyNotFoundException($"Услуга с id {id} не найдена.");
        }

        return service;
    }

    public void Update(ServiceDto service)
    {
        _context.Services.Update(service);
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

public sealed class StuffRepository
{
    private readonly DataContext _context;

    public StuffRepository(DataContext context)
    {
        _context = context;
    }

    public int Add(StuffDto stuff)
    {
        _context.Stuff.Add(stuff);
        _context.SaveChanges();
        return stuff.Id;
    }

    public List<StuffDto> GetAll()
    {
        return _context.Stuff.AsNoTracking().ToList();
    }

    public StuffDto GetById(int id)
    {
        var stuff = _context.Stuff.AsNoTracking().FirstOrDefault(s => s.Id == id);
        if (stuff == null)
        {
            throw new KeyNotFoundException($"Сотрудник с id {id} не найден.");
        }

        return stuff;
    }

    public void Update(StuffDto stuff)
    {
        _context.Stuff.Update(stuff);
        _context.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var entity = _context.Stuff.Find(id);
        if (entity != null)
        {
            _context.Stuff.Remove(entity);
            _context.SaveChanges();
        }
    }
}

