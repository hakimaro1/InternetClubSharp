using InternetClub.Core.Dtos;

namespace InternetClub.Core.IRepositories;

public interface IVisitsRepository
{
    int Add(VisitDto visit);

    List<VisitDto> GetAll();

    VisitDto GetById(int id);

    void Update(VisitDto visit);

    void DeleteById(int id);

    decimal SumTotalPrice();

    int CountVisits();

    double AverageDurationMinutes();

    List<StuffVisitsStatsDto> GetStuffVisitsStats();
}