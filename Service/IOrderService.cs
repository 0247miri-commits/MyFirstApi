using Entities;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public interface IOrderService
    {
        Task<ICollection<OrderItemDTO>> InsertOrderToDB(Order order);
        Task<ICollection<OrderItemDTO>> GetOrderItems(int id);

    }
}