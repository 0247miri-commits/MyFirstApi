using Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Repository;

namespace Store.Tests.Repositories
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class CategoryRepositoryTests : RepositoryTestBase
    {
        private readonly CategoryRepository _sut;

        public CategoryRepositoryTests(DatabaseFixture fixture) : base(fixture)
        {
            _sut = new CategoryRepository(Context, NullLogger<CategoryRepository>.Instance);
        }

        [Fact]
        public async Task GetCategoryFromDb_CategoryExists_ReturnsOnlyItsProducts()
        {
            Category stationery = await AddCategoryAsync("Stationery");
            Category home = await AddCategoryAsync("Home");
            await AddProductAsync(stationery, "Pen", 5m, "blue pen");
            await AddProductAsync(home, "Mug", 15m, "coffee mug");
            ClearTracking();

            ICollection<Product> result = await _sut.GetCategoryFromDb(stationery.id);

            Assert.Equal(["Pen"], result.Select(p => p.product_name));
        }

        [Fact]
        public async Task GetCategoryFromDb_CategoryMissing_ReturnsEmptyCollection()
        {
            ICollection<Product> result = await _sut.GetCategoryFromDb(int.MaxValue);

            Assert.Empty(result);
        }
    }
}
