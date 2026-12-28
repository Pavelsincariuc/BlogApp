namespace BlogApp.Repositories;

public interface IRepository<T> where T : class
{
    void Add(T item);
    List<T> GetAll();
    T? GetById(Guid id);
    void Update(T item);
    void Delete(T item);
}