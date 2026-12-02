using Entities;
using Microsoft.AspNetCore.Mvc;
using Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;
using static Service.DTOs.StoreDTOs;


namespace MyApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private IOrderService _service;
        private readonly ILogger<OrderController> logger;
        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _service = orderService;
            this.logger = logger;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<OrderItemDTO>> Get(int id)
        {
           ICollection<OrderItemDTO> order_Item = await _service.GetOrderItems(id);
            if (!order_Item.IsNullOrEmpty())
                return Ok(order_Item);
            return NotFound("An order does'nt exist in system");
            
        }
        [HttpPost]
        public async Task<ActionResult<OrderItemDTO>> Post(CreateOrderDTO order)
        {
            if (order == null)
                return BadRequest("No items found in that order");

            ICollection<OrderItemDTO> order_Item = await _service.InsertOrderToDB(order);

            if (!order_Item.IsNullOrEmpty())
                return Ok(order_Item);
            return NotFound("An order does'nt exist in system");

        }
    }
}


    
