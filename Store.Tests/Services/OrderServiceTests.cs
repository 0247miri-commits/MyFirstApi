using Entities;
using Moq;
using Repository;
using Service;
using static Service.DTOs.StoreDTOs;

namespace Store.Tests.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _repositoryMock = new();
        private readonly OrderService _sut;

        public OrderServiceTests()
        {
            _sut = new OrderService(_repositoryMock.Object, MapperFactory.Create());
        }

        private static Order_Item CreateOrderItem(int productId, string productName, int quantity) =>
            new() { product_id = productId, quantity = quantity, product = new Product { id = productId, product_name = productName } };

        [Fact]
        public async Task GetOrderItems_OrderHasItems_ReturnsItemsWithProductName()
        {
            _repositoryMock
                .Setup(r => r.GetOrderItems(4))
                .ReturnsAsync(new List<Order_Item> { CreateOrderItem(1, "Pen", 2) });

            ICollection<OrderItemDTO> result = await _sut.GetOrderItems(4);

            Assert.Equal([new OrderItemDTO(1, "Pen", 2)], result);
        }

        [Fact]
        public async Task InsertOrderToDB_ValidOrder_MapsItemsToOrderItems()
        {
            var createOrderDto = new CreateOrderDTO(9, [new CreateOrderItemDTO(1, 2), new CreateOrderItemDTO(3, 1)]);
            _repositoryMock
                .Setup(r => r.InsertOrderToDB(It.IsAny<Order>()))
                .ReturnsAsync(new List<Order_Item>());

            await _sut.InsertOrderToDB(createOrderDto);

            _repositoryMock.Verify(r => r.InsertOrderToDB(It.Is<Order>(o =>
                o.user_id == 9 &&
                o.Order_Items.Count == 2 &&
                o.Order_Items.Any(i => i.product_id == 1 && i.quantity == 2) &&
                o.Order_Items.Any(i => i.product_id == 3 && i.quantity == 1))), Times.Once);
        }

        [Fact]
        public async Task InsertOrderToDB_ValidOrder_ReturnsSavedItemsAsDtos()
        {
            _repositoryMock
                .Setup(r => r.InsertOrderToDB(It.IsAny<Order>()))
                .ReturnsAsync(new List<Order_Item> { CreateOrderItem(1, "Pen", 2) });

            ICollection<OrderItemDTO> result = await _sut.InsertOrderToDB(new CreateOrderDTO(9, [new CreateOrderItemDTO(1, 2)]));

            Assert.Equal([new OrderItemDTO(1, "Pen", 2)], result);
        }
    }
}
