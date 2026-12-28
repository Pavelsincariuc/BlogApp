using BlogApp.Services.DTOs;

namespace BlogApp.Services.ServicesInterfaces;

public interface ICommentService
{
    CommentDto Create(CreateCommentRequest request);
    List<CommentDto> GetAll(Guid? blogId);
    CommentDto? GetById(Guid id);
    CommentDto? Update(Guid id, UpdateCommentRequest request);
    bool Delete(Guid id);
}