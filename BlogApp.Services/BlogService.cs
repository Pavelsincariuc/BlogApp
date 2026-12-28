using BlogApp.Domain;
using BlogApp.Repositories;
using BlogApp.Services.DTOs;
using BlogApp.Services.ServicesInterfaces;
namespace BlogApp.Services;

public class BlogService : IBlogService
{
    private readonly IBlogRepository _blogRepository;
    private readonly IUserRepository _userRepository;

    public BlogService(IBlogRepository blogRepository, IUserRepository userRepository)
    {
        _blogRepository = blogRepository;
        _userRepository = userRepository;
    }

    public BlogDto Create(CreateBlogRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new BadRequestException("Заголовок не может быть пустым.");
        }

        if (request.Title.Length > 200)
        {
            throw new BadRequestException("Заголовок не длиннее 200 символов.");
        }

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            throw new BadRequestException("Текст блога не может быть пустым.");
        }

        if (request.UserId == Guid.Empty)
        {
            throw new BadRequestException("Не указан владелец блога (UserId).");
        }

        // у блога должен быть владелец, который есть в базе
        User? owner = _userRepository.GetById(request.UserId);
        if (owner == null)
        {
            throw new NotFoundException("Пользователь не найден.");
        }

        Blog blog = new Blog();
        blog.Id = Guid.NewGuid();
        blog.Title = request.Title;
        blog.Content = request.Content;
        blog.UserId = request.UserId;
        blog.CreatedAt = DateTime.UtcNow;
        blog.UpdatedAt = DateTime.UtcNow;

        _blogRepository.Add(blog);

        return MapToDto(blog);
    }

    public List<BlogDto> GetAll(Guid? userId)
    {
        List<Blog> blogs;

        if (userId == null)
        {
            blogs = _blogRepository.GetAll();
        }
        else
        {
            blogs = _blogRepository.GetByUserId(userId.Value);
        }

        List<BlogDto> result = new List<BlogDto>();

        foreach (Blog blog in blogs)
        {
            result.Add(MapToDto(blog));
        }

        return result;
    }

    public BlogDto? GetById(Guid id)
    {
        Blog? blog = _blogRepository.GetById(id);

        if (blog == null)
        {
            return null;
        }

        return MapToDto(blog);
    }

    public BlogDto? Update(Guid id, UpdateBlogRequest request)
    {
        Blog? blog = _blogRepository.GetById(id);

        if (blog == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new BadRequestException("Заголовок не может быть пустым.");
        }

        if (request.Title.Length > 200)
        {
            throw new BadRequestException("Заголовок не длиннее 200 символов.");
        }

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            throw new BadRequestException("Текст блога не может быть пустым.");
        }

        // владельца (UserId) не меняем
        blog.Title = request.Title;
        blog.Content = request.Content;
        blog.UpdatedAt = DateTime.UtcNow;

        _blogRepository.Update(blog);

        return MapToDto(blog);
    }

    public bool Delete(Guid id)
    {
        Blog? blog = _blogRepository.GetById(id);

        if (blog == null)
        {
            return false;
        }

        _blogRepository.Delete(blog);

        return true;
    }

    private BlogDto MapToDto(Blog blog)
    {
        BlogDto dto = new BlogDto();
        dto.Id = blog.Id;
        dto.Title = blog.Title;
        dto.Content = blog.Content;
        dto.UserId = blog.UserId;
        dto.CreatedAt = blog.CreatedAt;
        dto.UpdatedAt = blog.UpdatedAt;

        return dto;
    }
}