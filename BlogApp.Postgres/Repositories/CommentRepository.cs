using BlogApp.Domain;
using BlogApp.Postgres.Data;
using BlogApp.Repositories;

namespace BlogApp.Postgres;

public class CommentRepository : GenericRepository<Comment>, ICommentRepository
{
    public CommentRepository(BlogDbContext context) : base(context)
    {
    }

    public List<Comment> GetByBlogId(Guid blogId)
    {
        return _dbSet.Where(c => c.BlogId == blogId).ToList();
    }
}