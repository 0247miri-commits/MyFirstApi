using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class OrderRepository : IOrderRepository
    {

        private readonly storeDBContext _context;
        private readonly ILogger<OrderRepository> _logger;

        public OrderRepository(storeDBContext context, ILogger<OrderRepository> logger)
        {
            _context = context;
            _logger = logger;
        }


        public async Task<ICollection<Order_Item>> GetOrderItems(int id)
        {
            return await _context.Order_Items
                .Where(item => item.order_id == id)
                // נדרש כדי שהמיפוי ל-OrderItemDTO יקבל את שם המוצר
                .Include(item => item.product)
                .ToListAsync();
        }


      
           public async Task<ICollection<Order_Item>> InsertOrderToDB(Order order)
        {
            _context.Orders.Add(order);

            await _context.SaveChangesAsync();
            _logger.LogInformation("Order {OrderId} created for user {UserId} with {ItemCount} items",
                order.id, order.user_id, order.Order_Items.Count);

            return await GetOrderItems(order.id);

        }
    }

}

