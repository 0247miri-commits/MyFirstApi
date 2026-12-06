using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Repository;

namespace Store.Tests.Repositories
{
    [Collection(DatabaseCollection.Name)]
    [Trait("Category", "Integration")]
    public class OrderRepositoryTests : RepositoryTestBase
    {
        private readonly OrderRepository _sut;

        public OrderRepositoryTests(DatabaseFixture fixture) : base(fixture)
        {
            _sut = new OrderRepository(Context, NullLogger<OrderRepository>.Instance);
        }

        private async Task<(User User, Product Pen, Product Mug)> SeedUserAndProductsAsync()
        {
            User user = await AddUserAsync("buyer@b.com");
            Category category = await AddCategoryAsync("General");
            Product pen = await AddProductAsync(category, "Pen", 5m, "blue pen");
            Product mug = await AddProductAsync(category, "Mug", 15m, "coffee mug");
            return (user, pen, mug);
        }

        [Fact]
        public async Task InsertOrderToDB_NewOrder_SavesOrderWithItsItems()
        {
            var (user, pen, mug) = await SeedUserAndProductsAsync();
            ClearTracking();
            var order = new Order
            {
                user_id = user.Id,
                date = new DateOnly(2026, 1, 1),
                Order_Items =
                [
                    new Order_Item { product_id = pen.id, quantity = 2 },
                    new Order_Item { product_id = mug.id, quantity = 1 }
                ]
            };

            await _sut.InsertOrderToDB(order);
            ClearTracking();

            int savedItemCount = await Context.Order_Items.CountAsync(item => item.order_id == order.id);
            Assert.Equal(2, savedItemCount);
        }

        [Fact]
        public async Task InsertOrderToDB_NewOrder_ReturnsSavedItems()
        {
            var (user, pen, _) = await SeedUserAndProductsAsync();
            var order = new Order
            {
                user_id = user.Id,
                date = new DateOnly(2026, 1, 1),
                Order_Items = [new Order_Item { product_id = pen.id, quantity = 3 }]
            };

            ICollection<Order_Item> result = await _sut.InsertOrderToDB(order);

            Assert.Equal([(pen.id, 3)], result.Select(item => (item.product_id, item.quantity)));
        }

        [Fact]
        public async Task GetOrderItems_SeveralOrders_ReturnsOnlyItemsOfRequestedOrder()
        {
            var (user, pen, mug) = await SeedUserAndProductsAsync();
            Order requested = await AddOrderAsync(user, (pen, 2));
            await AddOrderAsync(user, (mug, 5));
            ClearTracking();

            ICollection<Order_Item> result = await _sut.GetOrderItems(requested.id);

            Assert.Equal([(pen.id, 2)], result.Select(item => (item.product_id, item.quantity)));
        }

        [Fact]
        public async Task GetOrderItems_OrderHasItems_LoadsProductOfEachItem()
        {
            var (user, pen, _) = await SeedUserAndProductsAsync();
            Order order = await AddOrderAsync(user, (pen, 2));
            ClearTracking();

            ICollection<Order_Item> result = await _sut.GetOrderItems(order.id);

            Assert.All(result, item => Assert.NotNull(item.product));
        }
    }
}
