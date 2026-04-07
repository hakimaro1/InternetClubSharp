using InternetClub.Core;
using InternetClub.Core.Dtos;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Dal.Repositories;

public interface IVisitRepository : IRepository<VisitDto>
{
    List<VisitDto> GetAllWithRefs();
    VisitDto? GetByIdWithRefs(int id);
}

public sealed class VisitRepository(DataContext db) : Repository<VisitDto>(db), IVisitRepository
{
    public List<VisitDto> GetAllWithRefs() =>
        Db.Visits
            .AsNoTracking()
            .Include(v => v.Client)
            .Include(v => v.Service)
            .Include(v => v.Stuff)
            .ToList();

    public VisitDto? GetByIdWithRefs(int id) =>
        Db.Visits
            .AsNoTracking()
            .Include(v => v.Client)
            .Include(v => v.Service)
            .Include(v => v.Stuff)
            .FirstOrDefault(v => v.Id == id);
}


