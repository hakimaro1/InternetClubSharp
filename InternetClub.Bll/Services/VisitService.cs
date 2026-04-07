using InternetClub.Core;
using InternetClub.Core.Dtos;
using InternetClub.Dal.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Bll.Services;

public sealed record ClientVisitLine(
    int ClientId,
    string ClientName,
    int VisitId,
    TimeOnly StartDateTime,
    int Duration,
    string ServiceTitle,
    decimal TotalPrice
);

public sealed record ClientVisitsByStuffResult(
    int StuffId,
    string StuffName,
    int TotalVisits,
    decimal TotalRevenue,
    List<ClientVisitLine> Lines
);

public sealed class VisitService(IVisitRepository repo, DataContext db)
{
    public VisitDto Create(VisitDto visit) => repo.Add(visit);
    public List<VisitDto> GetAll() => repo.GetAllWithRefs();
    public VisitDto? GetById(int id) => repo.GetByIdWithRefs(id);

    public VisitDto? Update(int id, Action<VisitDto> mutate)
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

    // Агрегационный запрос по нескольким сущностям:
    // получить список клиентов и их посещений, оформленных конкретным сотрудником (Staff) по ID.
    public ClientVisitsByStuffResult? GetClientVisitsByStuffId(int stuffId)
    {
        var stuff = db.Stuff.AsNoTracking().FirstOrDefault(s => s.Id == stuffId);
        if (stuff is null) return null;

        var lines = db.Visits
            .AsNoTracking()
            .Where(v => v.StuffId == stuffId)
            .Join(db.Clients.AsNoTracking(), v => v.ClientId, c => c.Id, (v, c) => new { v, c })
            .Join(db.Services.AsNoTracking(), vc => vc.v.ServiceId, s => s.Id, (vc, s) => new ClientVisitLine(
                vc.c.Id,
                $"{vc.c.LastName} {vc.c.FirstName}".Trim(),
                vc.v.Id,
                vc.v.StartDateTime,
                vc.v.Duration,
                s.Title,
                vc.v.TotalPrice
            ))
            .OrderBy(x => x.ClientName)
            .ThenByDescending(x => x.StartDateTime)
            .ToList();

        return new ClientVisitsByStuffResult(
            stuffId,
            stuff.FullName,
            lines.Count,
            lines.Sum(x => x.TotalPrice),
            lines
        );
    }
}


