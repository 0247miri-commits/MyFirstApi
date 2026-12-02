using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Entities;
using Service;
using static Service.DTOs.StoreDTOs;

namespace MyApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> logger;
        private IProductService _service;
        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _service = productService;
            this.logger = logger;
        }

        //("{id}")

        [HttpGet]
        public async Task<ActionResult<ProductDTO>> Get(string? desc, int? minPrice, int? maxPrice, [FromQuery] int?[] categoryIds, int position = 1, int skip = 8)
        {(List<ProductDTO> Items, int TotalCount)  = await _service.GetProducts(position,skip,desc,minPrice,maxPrice,categoryIds);
            if (TotalCount > 0)
                return Ok(Items);
            return NotFound("A product hadn't found");

        }
    }
}
