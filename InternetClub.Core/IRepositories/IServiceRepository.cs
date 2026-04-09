using InternetClub.Core.Dtos;

namespace InternetClub.Core.IRepositories;

public interface IServiceRepository
{
    int Add(ServiceDto service);

    List<ServiceDto> GetAll();

    ServiceDto GetById(int id);

    void Update(ServiceDto service);

    void DeleteById(int id);
}