using InternetClub.Core;
using InternetClub.Core.Dtos;
using InternetClub.Core.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace InternetClub.Dal;

public class VisitsRepository : IVisitsRepository
{
    private readonly DataContext _context;

    public VisitsRepository(DataContext context)
    {
        _context = context;
    }

    public int Add(VisitDto visit)
    {
        _context.Visits.Add(visit);
        _context.SaveChanges();
        return visit.Id;
    }

    public List<VisitDto> GetAll()
    {
        return _context.Visits.AsNoTracking().ToList();
    }

    public VisitDto GetById(int id)
    {
        var visit = _context.Visits.AsNoTracking().FirstOrDefault(v => v.Id == id);
        if (visit == null)
        {
            throw new KeyNotFoundException($"Poseshchenie s id {id} ne naideno.");
        }

        return visit;
    }

    public void Update(VisitDto visit)
    {
        var entity = _context.Visits.Find(visit.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Poseshchenie s id {visit.Id} ne naideno.");
        }

        entity.ClientId = visit.ClientId;
        entity.ServiceId = visit.ServiceId;
        entity.StuffId = visit.StuffId;
        entity.StartDateTime = visit.StartDateTime;
        entity.Duration = visit.Duration;
        entity.TotalPrice = visit.TotalPrice;
        _context.SaveChanges();
    }

    public void DeleteById(int id)
    {
        var entity = _context.Visits.Find(id);
        if (entity != null)
        {
            _context.Visits.Remove(entity);
            _context.SaveChanges();
        }
    }

    public decimal SumTotalPrice()
    {
        return _context.Visits.AsNoTracking().Sum(v => v.TotalPrice);
    }

    public int CountVisits()
    {
        return _context.Visits.AsNoTracking().Count();
    }

    public double AverageDurationMinutes()
    {
        return _context.Visits.AsNoTracking().Any()
            ? _context.Visits.AsNoTracking().Average(v => (double)v.Duration)
            : 0d;
    }
    //агрегационный запрос по нескольким сущностям” через EF Core:
    //DTO результата и метод в IVisitsRepository/VisitsRepository,
    //который группирует Visits по сотрудникам (Stuff) и считает Count/Sum/Average
    //(это join Visits + Stuff, т.е. несколько сущностей). 
    public List<StuffVisitsStatsDto> GetStuffVisitsStats()
    {
        return _context.Visits.AsNoTracking()
            .Join(
                _context.Stuff.AsNoTracking(),
                v => v.StuffId,
                s => s.Id,
                (v, s) => new { Visit = v, Stuff = s }
            )
            .GroupBy(x => new { x.Stuff.Id, x.Stuff.FullName })
            .Select(g => new StuffVisitsStatsDto
            {
                StuffId = g.Key.Id,
                StuffFullName = g.Key.FullName,
                VisitsCount = g.Count(),//VisitsCount (сколько визитов у сотрудника)
                TotalRevenue = g.Sum(x => x.Visit.TotalPrice),//TotalRevenue (сумма TotalPrice по визитам)
                AverageDurationMinutes = g.Average(x => (double)x.Visit.Duration)//AverageDurationMinutes (средняя длительность)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToList();
    }
}