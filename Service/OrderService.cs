using AutoMapper;
using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public class OrderService : IOrderService
    {
        private readonly IMapper _mapper;

        private readonly IOrderRepository _repository;
        public OrderService(IOrderRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;

        }


        public async Task<ICollection<OrderItemDTO>> InsertOrderToDB(CreateOrderDTO order)
        {
            ICollection<Order_Item> orderItems = await _repository.InsertOrderToDB(_mapper.Map<Order>(order));
            return _mapper.Map<ICollection<OrderItemDTO>>(orderItems);
        }

        public async Task<ICollection<OrderItemDTO>> GetOrderItems(int id)
        {
             ICollection<Order_Item> orderItems = await _repository.GetOrderItems(id);
            return _mapper.Map< ICollection<OrderItemDTO>>(orderItems) ;
        }

    }
}
