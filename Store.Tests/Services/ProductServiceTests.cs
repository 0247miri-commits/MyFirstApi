using Entities;
using Moq;
using Repository;
using Service;
using static Service.DTOs.StoreDTOs;

namespace Store.Tests.Services
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repositoryMock = new();
        private readonly ProductService _sut;

        public ProductServiceTests()
        {
            _sut = new ProductService(_repositoryMock.Object, MapperFactory.Create());
        }

        [Fact]
        public async Task GetProducts_RepositoryReturnsProducts_ReturnsMappedItemsAndTotalCount()
        {
            var products = new List<Product>
            {
                new() { id = 1, product_name = "Pen", price = 5m, description = "Blue pen", image_name = "pen.png" },
                new() { id = 2, product_name = "Book", price = 40m, description = "Notebook", image_name = "book.png" }
            };
            _repositoryMock
                .Setup(r => r.getProducts(1, 10, null, null, null, It.IsAny<int?[]>()))
                .ReturnsAsync((products, 25));

            var (items, totalCount) = await _sut.GetProducts(1, 10, null, null, null, []);

            Assert.Equal(25, totalCount);
            Assert.Equal(
                [new ProductDTO(1, "Pen", 5m, "Blue pen", "pen.png"), new ProductDTO(2, "Book", 40m, "Notebook", "book.png")],
                items);
        }

        [Fact]
        public async Task GetProducts_WithFilters_PassesFiltersToRepositoryUnchanged()
        {
            int?[] categoryIds = [3, 4];
            _repositoryMock
                .Setup(r => r.getProducts(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string?>(),
                    It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?[]>()))
                .ReturnsAsync((new List<Product>(), 0));

            await _sut.GetProducts(2, 5, "pen", 10, 100, categoryIds);

            _repositoryMock.Verify(r => r.getProducts(2, 5, "pen", 10, 100, categoryIds), Times.Once);
        }
    }
}
