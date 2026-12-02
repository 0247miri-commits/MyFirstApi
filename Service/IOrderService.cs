using Entities;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public interface IOrderService
    {
        Task<ICollection<OrderItemDTO>> InsertOrderToDB(CreateOrderDTO order);
        Task<ICollection<OrderItemDTO>> GetOrderItems(int id);

    }
}