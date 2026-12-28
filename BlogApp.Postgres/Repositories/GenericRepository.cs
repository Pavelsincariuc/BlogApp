using BlogApp.Postgres.Data;
using BlogApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BlogApp.Postgres;

public class GenericRepository<T> : IRepository<T> where T : class
{
    protected readonly BlogDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(BlogDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public void Add(T item)
    {
        _dbSet.Add(item);
        _context.SaveChanges();
    }

    public List<T> GetAll()
    {
        return _dbSet.ToList();
    }

    public T? GetById(Guid id)
    {
        return _dbSet.Find(id);
    }

    public void Update(T item)
    {
        _dbSet.Update(item);
        _context.SaveChanges();
    }

    public void Delete(T item)
    {
        _dbSet.Remove(item);
        _context.SaveChanges();
    }
}