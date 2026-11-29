using Entities;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public interface ICategoryService
    {
        Task<ICollection<ProductDTO>> GetProductListByCategory(int id);
    }
}