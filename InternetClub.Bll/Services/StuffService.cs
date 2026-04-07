using InternetClub.Core.Dtos;
using InternetClub.Dal.Repositories;

namespace InternetClub.Bll.Services;

public sealed class StuffService(IStuffRepository repo)
{
    public StuffDto Create(StuffDto stuff) => repo.Add(stuff);
    public List<StuffDto> GetAll() => repo.GetAll();
    public StuffDto? GetById(int id) => repo.GetById(id);

    public StuffDto? Update(int id, Action<StuffDto> mutate)
    {
        var entity = repo.GetById(id);
        if (entity is null) return null;
        mutate(entity);
        return repo.Update(entity);
    }

    public bool Delete(int id)
    {
        var entity = repo.GetById(id);
        if (entity is null) return false;
        repo.Delete(entity);
        return true;
    }
}


