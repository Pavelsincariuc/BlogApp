using BlogApp.Domain;

namespace BlogApp.Repositories;

public interface IUserRepository : IRepository<User>
{
    bool UsernameExists(string username, Guid? exceptUserId);
}