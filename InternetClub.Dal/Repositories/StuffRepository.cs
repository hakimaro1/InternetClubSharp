using InternetClub.Core;
using InternetClub.Core.Dtos;

namespace InternetClub.Dal.Repositories;

public interface IStuffRepository : IRepository<StuffDto>;

public sealed class StuffRepository(DataContext db) : Repository<StuffDto>(db), IStuffRepository;


