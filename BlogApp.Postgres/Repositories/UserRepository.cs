using BlogApp.Domain;
using BlogApp.Postgres.Data;
using BlogApp.Repositories;

namespace BlogApp.Postgres;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(BlogDbContext context) : base(context)
    {
    }

    public bool UsernameExists(string username, Guid? exceptUserId)
    {
        if (exceptUserId == null)
        {
            return _dbSet.Any(u => u.Username == username);
        }

        return _dbSet.Any(u => u.Username == username && u.Id != exceptUserId.Value);
    }
}