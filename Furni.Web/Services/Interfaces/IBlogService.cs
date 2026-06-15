using Furni.Web.Models;

namespace Furni.Web.Services.Interfaces
{
    public interface IBlogService
    {
        Task<List<Blog>> GetAllAsync();
        Task CreateAsync(Blog blog);
        Task DeleteAsync(int id);
    }
}
