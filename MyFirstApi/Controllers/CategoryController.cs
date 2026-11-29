using Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Service;
using System.Text.Json;
using System.Threading.Tasks.Dataflow;
using static Service.DTOs.StoreDTOs;

namespace MyApiProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {

        

      
            private ICategoryService _service;
        private readonly ILogger<CategoryController> logger;
            public CategoryController(ICategoryService categoryService,ILogger<CategoryController> logger)
            {
                _service = categoryService;
                  this.logger = logger;

            }

            [HttpGet("{id}")]
            public async Task<ActionResult<ICollection<ProductDTO>>> Get(int id)
            {
                ICollection<ProductDTO> products = await _service.GetProductListByCategory(id);
                if (products != null)
                    return Ok(products);
                return NotFound("No products exist for that category");

            }
        }


    
}
