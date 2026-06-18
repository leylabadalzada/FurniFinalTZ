using Furni.Web.DTOs.Products;
using Furni.Web.Extentions;
using Furni.Web.Models;
using Furni.Web.Repositories.Interfaces;
using Furni.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Furni.Web.Services.Implements
{
    public class ProductService : IProductService
    {
        readonly IGenericRepository<Product> _repository;
        readonly IWebHostEnvironment _env;
        readonly IHttpContextAccessor _accessor;
        public ProductService(IGenericRepository<Product> repository, IWebHostEnvironment env, IHttpContextAccessor accessor)
        {
            _repository = repository;
            _env = env;
            _accessor = accessor;
        }
        public async Task CreateAysnc(ProductCreateDto dto)
        {
            var product = new Product()
            {
                Name = dto.Name,
                Price = dto.Price
            };
            var image = dto.Image.UploadFile(_env.WebRootPath, "images/products");
            product.Image = $"{_accessor.HttpContext.Request.Scheme}://{_accessor.HttpContext.Request.Host}/images/products/{image}";
            await _repository.AddAsync(product);
            await _repository.SaveAsync();
        }
        public async Task<List<ProductGetDto>> GetAll()
        {
            var query = _repository.GetAll(false);
            var dtos = await query.Select(product => new ProductGetDto
            {
                Name = product.Name,
                Price = product.Price,
                Image = product.Image,
                Id = product.Id
            }).ToListAsync();
            return dtos;
        }
        public async Task<ProductGetDto> GetSingleAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id, false);
            if (category == null) throw new NotFoundException("product");
            var dto = new ProductGetDto()
            {
                Id = category.Id,
                Name = category.Name,
            };
            return dto;
        }
        public async Task RemoveAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id, true);
            if (product == null) throw new NotFoundException("product");
            _repository.Remove(product);
            await _repository.SaveAsync();
        }
        public async Task UpdateAsync(int id, ProductUpdateDto dto)
        {
            var product = await _repository.GetByIdAsync(id, true);
            if (product == null) throw new NotFoundException("product");
            product.Name = dto.Name != null ? dto.Name : product.Name;
            _repository.Update(product);
            await _repository.SaveAsync();
        }

        // 👇 Əlavə edildi
        public async Task<ProductGetDto> GetById(int id)
        {
            var product = await _repository.GetByIdAsync(id, false);
            if (product == null) throw new NotFoundException("product");
            var dto = new ProductGetDto()
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Image = product.Image
            };
            return dto;
        }
    }
}
