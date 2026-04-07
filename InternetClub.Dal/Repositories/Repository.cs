using InternetClub.Core;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Dal.Repositories;

public class Repository<T>(DataContext db) : IRepository<T>
    where T : class
{
    protected readonly DataContext Db = db;
    protected readonly DbSet<T> Set = db.Set<T>();

    public T Add(T entity)
    {
        Set.Add(entity);
        Db.SaveChanges();
        return entity;
    }

    public T Update(T entity)
    {
        Set.Update(entity);
        Db.SaveChanges();
        return entity;
    }

    public void Delete(T entity)
    {
        Set.Remove(entity);
        Db.SaveChanges();
    }

    public T? GetById(int id) => Set.Find(id);
    public List<T> GetAll() => Set.AsNoTracking().ToList();
}


