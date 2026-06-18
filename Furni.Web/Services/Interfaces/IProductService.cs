using Furni.Web.DTOs.Products;
namespace Furni.Web.Services.Interfaces
{
    public interface IProductService
    {
        Task CreateAysnc(ProductCreateDto dto);
        Task RemoveAsync(int id);
        Task UpdateAsync(int id, ProductUpdateDto dto);
        Task<List<ProductGetDto>> GetAll();
        Task<ProductGetDto> GetSingleAsync(int id);
        Task<ProductGetDto> GetById(int id);



    }
}
