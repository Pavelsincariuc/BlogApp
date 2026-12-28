using BlogApp.Domain;

namespace BlogApp.Repositories;

public interface ICommentRepository : IRepository<Comment>
{
    List<Comment> GetByBlogId(Guid blogId);
}