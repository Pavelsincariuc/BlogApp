using BlogApp.Domain;
using BlogApp.Services.DTOs;
using BlogApp.Services.ServicesInterfaces;
using BlogApp.Repositories;

namespace BlogApp.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly IBlogRepository _blogRepository;
    private readonly IUserRepository _userRepository;

    public CommentService(
        ICommentRepository commentRepository,
        IBlogRepository blogRepository,
        IUserRepository userRepository)
    {
        _commentRepository = commentRepository;
        _blogRepository = blogRepository;
        _userRepository = userRepository;
    }

    public CommentDto Create(CreateCommentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            throw new BadRequestException("Текст комментария не может быть пустым.");
        }

        if (request.Text.Length > 1000)
        {
            throw new BadRequestException("Комментарий не длиннее 1000 символов.");
        }

        if (request.BlogId == Guid.Empty)
        {
            throw new BadRequestException("Не указан блог (BlogId).");
        }

        if (request.UserId == Guid.Empty)
        {
            throw new BadRequestException("Не указан автор (UserId).");
        }

        // блог и автор должны существовать
        Blog? blog = _blogRepository.GetById(request.BlogId);
        if (blog == null)
        {
            throw new NotFoundException("Блог не найден.");
        }

        User? author = _userRepository.GetById(request.UserId);
        if (author == null)
        {
            throw new NotFoundException("Пользователь не найден.");
        }

        Comment comment = new Comment();
        comment.Id = Guid.NewGuid();
        comment.Text = request.Text;
        comment.BlogId = request.BlogId;
        comment.UserId = request.UserId;
        comment.CreatedAt = DateTime.UtcNow;
        comment.UpdatedAt = DateTime.UtcNow;

        _commentRepository.Add(comment);

        return MapToDto(comment);
    }

    public List<CommentDto> GetAll(Guid? blogId)
    {
        List<Comment> comments;

        if (blogId == null)
        {
            comments = _commentRepository.GetAll();
        }
        else
        {
            comments = _commentRepository.GetByBlogId(blogId.Value);
        }

        List<CommentDto> result = new List<CommentDto>();

        foreach (Comment comment in comments)
        {
            result.Add(MapToDto(comment));
        }

        return result;
    }

    public CommentDto? GetById(Guid id)
    {
        Comment? comment = _commentRepository.GetById(id);

        if (comment == null)
        {
            return null;
        }

        return MapToDto(comment);
    }

    public CommentDto? Update(Guid id, UpdateCommentRequest request)
    {
        Comment? comment = _commentRepository.GetById(id);

        if (comment == null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(request.Text))
        {
            throw new BadRequestException("Текст комментария не может быть пустым.");
        }

        if (request.Text.Length > 1000)
        {
            throw new BadRequestException("Комментарий не длиннее 1000 символов.");
        }

        // блог и автора не меняем
        comment.Text = request.Text;
        comment.UpdatedAt = DateTime.UtcNow;

        _commentRepository.Update(comment);

        return MapToDto(comment);
    }

    public bool Delete(Guid id)
    {
        Comment? comment = _commentRepository.GetById(id);

        if (comment == null)
        {
            return false;
        }

        _commentRepository.Delete(comment);

        return true;
    }

    private CommentDto MapToDto(Comment comment)
    {
        CommentDto dto = new CommentDto();
        dto.Id = comment.Id;
        dto.Text = comment.Text;
        dto.BlogId = comment.BlogId;
        dto.UserId = comment.UserId;
        dto.CreatedAt = comment.CreatedAt;
        dto.UpdatedAt = comment.UpdatedAt;

        return dto;
    }
}