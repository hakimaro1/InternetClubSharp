using InternetClub.Core;
using InternetClub.Core.Dtos;

namespace InternetClub.Dal.Repositories;

public interface IClientRepository : IRepository<ClientDto>;

public sealed class ClientRepository(DataContext db) : Repository<ClientDto>(db), IClientRepository;


