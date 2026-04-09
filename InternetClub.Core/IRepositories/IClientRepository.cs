using InternetClub.Core.Dtos;

namespace InternetClub.Core.IRepositories;

public interface IClientRepository
{
    int Add(ClientDto client);

    List<ClientDto> GetAll();

    ClientDto GetById(int id);

    void Update(ClientDto client);

    void DeleteById(int id);
}