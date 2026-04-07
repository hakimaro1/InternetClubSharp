namespace InternetClub.Dal.Repositories;

public interface IRepository<T> where T : class
{
    T Add(T entity);
    T Update(T entity);
    void Delete(T entity);

    T? GetById(int id);
    List<T> GetAll();
}




