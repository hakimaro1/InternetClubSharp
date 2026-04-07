using InternetClub.Core.Dtos;
using InternetClub.Dal.Repositories;

namespace InternetClub.Bll.Services;

public sealed class ServiceService(IServiceRepository repo)
{
    public ServiceDto Create(ServiceDto service) => repo.Add(service);
    public List<ServiceDto> GetAll() => repo.GetAll();
    public ServiceDto? GetById(int id) => repo.GetById(id);

    public ServiceDto? Update(int id, Action<ServiceDto> mutate)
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


