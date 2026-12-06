using Entities;
using Moq;
using Repository;
using Service;
using static Service.DTOs.StoreDTOs;

namespace Store.Tests.Services
{
    public class CategoryServiceTests
    {
        private readonly Mock<ICategoryRepository> _repositoryMock = new();
        private readonly CategoryService _sut;

        public CategoryServiceTests()
        {
            _sut = new CategoryService(_repositoryMock.Object, MapperFactory.Create());
        }

        [Fact]
        public async Task GetProductListByCategory_CategoryHasProducts_ReturnsMappedProducts()
        {
            _repositoryMock
                .Setup(r => r.GetCategoryFromDb(2))
                .ReturnsAsync(new List<Product>
                {
                    new() { id = 1, product_name = "Pen", price = 5m, description = "Blue pen", image_name = "pen.png" }
                });

            ICollection<ProductDTO> result = await _sut.GetProductListByCategory(2);

            Assert.Equal([new ProductDTO(1, "Pen", 5m, "Blue pen", "pen.png")], result);
        }

        [Fact]
        public async Task GetProductListByCategory_CategoryEmpty_ReturnsEmptyCollection()
        {
            _repositoryMock.Setup(r => r.GetCategoryFromDb(It.IsAny<int>())).ReturnsAsync(new List<Product>());

            ICollection<ProductDTO> result = await _sut.GetProductListByCategory(5);

            Assert.Empty(result);
        }
    }
}
