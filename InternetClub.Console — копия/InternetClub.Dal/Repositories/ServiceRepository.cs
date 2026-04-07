using InternetClub.Core;
using InternetClub.Core.Dtos;

namespace InternetClub.Dal.Repositories;

public interface IServiceRepository : IRepository<ServiceDto>;

public sealed class ServiceRepository(DataContext db) : Repository<ServiceDto>(db), IServiceRepository;


