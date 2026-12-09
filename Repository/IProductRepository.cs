using Entities;

namespace Repository
{
    public interface IProductRepository
    {
        //In C#, methods are written in PascalCase: GetProducts
        Task<(List<Product> Items, int TotalCount)> getProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice,
    int?[] categoryIds);
    }
}