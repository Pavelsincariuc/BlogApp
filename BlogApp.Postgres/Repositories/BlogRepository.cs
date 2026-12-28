using BlogApp.Domain;
using BlogApp.Postgres.Data;
using BlogApp.Repositories;

namespace BlogApp.Postgres;

public class BlogRepository : GenericRepository<Blog>, IBlogRepository
{
    public BlogRepository(BlogDbContext context) : base(context)
    {
    }

    public List<Blog> GetByUserId(Guid userId)
    {
        return _dbSet.Where(b => b.UserId == userId).ToList();
    }
}