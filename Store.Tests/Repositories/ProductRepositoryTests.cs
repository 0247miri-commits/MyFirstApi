using Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Repository;

namespace Store.Tests.Repositories
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class ProductRepositoryTests : RepositoryTestBase
    {
        private readonly ProductRepository _sut;

        public ProductRepositoryTests(DatabaseFixture fixture) : base(fixture)
        {
            _sut = new ProductRepository(Context, NullLogger<ProductRepository>.Instance);
        }

        // קטלוג קבוע: חמישה מוצרים בשתי קטגוריות, במחירים שונים כדי לבדוק מיון וסינון
        private async Task<(Category Stationery, Category Home)> SeedCatalogAsync()
        {
            Category stationery = await AddCategoryAsync("Stationery");
            Category home = await AddCategoryAsync("Home");
            await AddProductAsync(stationery, "Pen", 5m, "blue pen");
            await AddProductAsync(stationery, "Book", 40m, "notebook");
            await AddProductAsync(home, "Mug", 15m, "coffee mug");
            await AddProductAsync(home, "Lamp", 80m, "desk lamp");
            await AddProductAsync(home, "Chair", 120m, "office chair");
            ClearTracking();
            return (stationery, home);
        }

        private static string[] NamesOf(IEnumerable<Product> products) =>
            products.Select(p => p.product_name).ToArray();

        [Fact]
        public async Task GetProducts_NoFilters_ReturnsAllProductsOrderedByPrice()
        {
            await SeedCatalogAsync();

            var (items, _) = await _sut.getProducts(1, 10, null, null, null, []);

            Assert.Equal(["Pen", "Mug", "Book", "Lamp", "Chair"], NamesOf(items));
        }

        [Theory]
        [InlineData("pen", null, null, new[] { "Pen" })]
        [InlineData(null, 40, null, new[] { "Book", "Lamp", "Chair" })]
        [InlineData(null, null, 15, new[] { "Pen", "Mug" })]
        [InlineData(null, 10, 100, new[] { "Mug", "Book", "Lamp" })]
        public async Task GetProducts_WithFilter_ReturnsOnlyMatchingProducts(
            string? description, int? minPrice, int? maxPrice, string[] expectedNames)
        {
            await SeedCatalogAsync();

            var (items, _) = await _sut.getProducts(1, 10, description, minPrice, maxPrice, []);

            Assert.Equal(expectedNames, NamesOf(items));
        }

        [Fact]
        public async Task GetProducts_CategoryFilter_ReturnsOnlyProductsOfThatCategory()
        {
            var (stationery, _) = await SeedCatalogAsync();

            var (items, _) = await _sut.getProducts(1, 10, null, null, null, [stationery.id]);

            Assert.Equal(["Pen", "Book"], NamesOf(items));
        }

        [Fact]
        public async Task GetProducts_SecondPage_ReturnsNextItemsInPriceOrder()
        {
            await SeedCatalogAsync();

            var (items, _) = await _sut.getProducts(2, 2, null, null, null, []);

            Assert.Equal(["Book", "Lamp"], NamesOf(items));
        }

        [Fact]
        public async Task GetProducts_FilteredAndPaged_TotalCountCountsAllMatchingProducts()
        {
            await SeedCatalogAsync();

            var (items, totalCount) = await _sut.getProducts(1, 1, null, 15, null, []);

            Assert.Equal((1, 4), (items.Count, totalCount));
        }

        [Fact]
        public async Task GetProducts_AnyQuery_LoadsCategoryOfEachProduct()
        {
            await SeedCatalogAsync();

            var (items, _) = await _sut.getProducts(1, 10, null, null, null, []);

            Assert.All(items, product => Assert.NotNull(product.category));
        }
    }
}
