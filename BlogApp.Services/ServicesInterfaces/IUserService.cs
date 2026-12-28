using BlogApp.Services.DTOs;

namespace BlogApp.Services.ServicesInterfaces;

public interface IUserService
{
    UserDto Create(CreateUserRequest request);
    List<UserDto> GetAll();
    UserDto? GetById(Guid id);
    UserDto? Update(Guid id, UpdateUserRequest request);
    bool Delete(Guid id);
}