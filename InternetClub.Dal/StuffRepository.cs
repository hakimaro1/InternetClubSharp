using InternetClub.Core;
using InternetClub.Core.Dtos;
using InternetClub.Core.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Dal;

public class StuffRepository : IStuffRepository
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
            throw new KeyNotFoundException($"Sotrudnik s id {id} ne naiden.");
        }

        return stuff;
    }

    public void Update(StuffDto stuff)
    {
        var entity = _context.Stuff.Find(stuff.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Sotrudnik s id {stuff.Id} ne naiden.");
        }

        entity.FullName = stuff.FullName;
        entity.Enum = stuff.Enum;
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