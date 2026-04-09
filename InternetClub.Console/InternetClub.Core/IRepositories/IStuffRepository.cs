using InternetClub.Core.Dtos;

namespace InternetClub.Core.IRepositories;

public interface IStuffRepository
{
    int Add(StuffDto stuff);

    List<StuffDto> GetAll();

    StuffDto GetById(int id);

    void Update(StuffDto stuff);

    void DeleteById(int id);
}