using InternetClub.Core;
using InternetClub.Core.Dtos;
using InternetClub.Core.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Dal;

public class ClientRepository : IClientRepository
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
            throw new KeyNotFoundException($"Klient s id {id} ne naiden.");
        }

        return client;
    }

    public void Update(ClientDto client)
    {
        var entity = _context.Clients.Find(client.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Klient s id {client.Id} ne naiden.");
        }

        entity.LastName = client.LastName;
        entity.FirstName = client.FirstName;
        entity.Phone = client.Phone;
        entity.Email = client.Email;
        entity.RegistrationDate = client.RegistrationDate;
        entity.Balance = client.Balance;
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