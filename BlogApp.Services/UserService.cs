using BlogApp.Domain;
using BlogApp.Repositories;
using BlogApp.Services.DTOs;
using BlogApp.Services.ServicesInterfaces;


namespace BlogApp.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public UserDto Create(CreateUserRequest request)
    {
        CheckUsername(request.Username);
        CheckPassword(request.Password);

        bool nameTaken = _userRepository.UsernameExists(request.Username, null);
        if (nameTaken)
        {
            throw new ConflictException("Имя '" + request.Username + "' уже занято.");
        }

        User user = new User();
        user.Id = Guid.NewGuid();
        user.Username = request.Username;
        user.Password = request.Password;
        user.CreatedAt = DateTime.UtcNow;
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Add(user);

        return MapToDto(user);
    }

    public List<UserDto> GetAll()
    {
        List<User> users = _userRepository.GetAll();
        List<UserDto> result = new List<UserDto>();

        foreach (User user in users)
        {
            result.Add(MapToDto(user));
        }

        return result;
    }

    public UserDto? GetById(Guid id)
    {
        User? user = _userRepository.GetById(id);

        if (user == null)
        {
            return null;
        }

        return MapToDto(user);
    }

    public UserDto? Update(Guid id, UpdateUserRequest request)
    {
        User? user = _userRepository.GetById(id);

        if (user == null)
        {
            return null;
        }

        CheckUsername(request.Username);

        bool nameTaken = _userRepository.UsernameExists(request.Username, id);
        if (nameTaken)
        {
            throw new ConflictException("Имя '" + request.Username + "' уже занято.");
        }

        user.Username = request.Username;
        user.UpdatedAt = DateTime.UtcNow;

        _userRepository.Update(user);

        return MapToDto(user);
    }

    public bool Delete(Guid id)
    {
        User? user = _userRepository.GetById(id);

        if (user == null)
        {
            return false;
        }

        _userRepository.Delete(user);

        return true;
    }

    private void CheckUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new BadRequestException("Имя пользователя не может быть пустым.");
        }

        if (username.Length < 3 || username.Length > 50)
        {
            throw new BadRequestException("Имя пользователя должно быть от 3 до 50 символов.");
        }

        foreach (char c in username)
        {
            bool allowed = char.IsLetterOrDigit(c) || c == '_';

            if (allowed == false)
            {
                throw new BadRequestException("Имя может содержать только буквы, цифры и знак _");
            }
        }
    }

    private void CheckPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new BadRequestException("Пароль не может быть пустым.");
        }

        if (password.Length < 8)
        {
            throw new BadRequestException("Пароль должен быть не короче 8 символов.");
        }

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;
        bool hasSpecial = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c))
            {
                hasUpper = true;
            }
            else if (char.IsLower(c))
            {
                hasLower = true;
            }
            else if (char.IsDigit(c))
            {
                hasDigit = true;
            }
            else if (char.IsWhiteSpace(c) == false)
            {
                hasSpecial = true;
            }
        }

        if (hasUpper == false)
        {
            throw new BadRequestException("В пароле должна быть хотя бы одна заглавная буква.");
        }

        if (hasLower == false)
        {
            throw new BadRequestException("В пароле должна быть хотя бы одна строчная буква.");
        }

        if (hasDigit == false)
        {
            throw new BadRequestException("В пароле должна быть хотя бы одна цифра.");
        }

        if (hasSpecial == false)
        {
            throw new BadRequestException("В пароле должен быть хотя бы один специальный символ (например ! @ # $ %).");
        }
    }

    private UserDto MapToDto(User user)
    {
        UserDto dto = new UserDto();
        dto.Id = user.Id;
        dto.Username = user.Username;
        dto.CreatedAt = user.CreatedAt;
        dto.UpdatedAt = user.UpdatedAt;

        return dto;
    }
}