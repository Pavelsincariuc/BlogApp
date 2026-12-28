using BlogApp.Domain;

namespace BlogApp.Repositories;

public interface IBlogRepository : IRepository<Blog>
{
    List<Blog> GetByUserId(Guid userId);
}