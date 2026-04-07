using InternetClub.Core.Dtos;
using InternetClub.Dal.Repositories;

namespace InternetClub.Bll.Services;

public sealed class ClientService(IClientRepository repo)
{
    public ClientDto Create(ClientDto client) => repo.Add(client);
    public List<ClientDto> GetAll() => repo.GetAll();
    public ClientDto? GetById(int id) => repo.GetById(id);

    public ClientDto? Update(int id, Action<ClientDto> mutate)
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


