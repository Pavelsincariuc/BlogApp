using BlogApp.Services.DTOs;

namespace BlogApp.Services.ServicesInterfaces;

public interface IBlogService
{
    BlogDto Create(CreateBlogRequest request);
    List<BlogDto> GetAll(Guid? userId);
    BlogDto? GetById(Guid id);
    BlogDto? Update(Guid id, UpdateBlogRequest request);
    bool Delete(Guid id);
}