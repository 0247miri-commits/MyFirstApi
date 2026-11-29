using Entities;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public interface IProductService
    {

        Task<(List<ProductDTO> Items, int TotalCount)> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds);
    }
}