using Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ILogger<CategoryRepository> _logger;
        private readonly storeDBContext _context;
        public CategoryRepository(storeDBContext context, ILogger<CategoryRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<ICollection<Product>> GetCategoryFromDb(int id)
        {
            var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.id == id);
            if (category is null)
            {
                _logger.LogInformation("Category {CategoryId} was not found", id);
                return new List<Product>();
            }

            _logger.LogInformation("Returning {ProductCount} products of category {CategoryId} ({CategoryName})",
                category.Products.Count, id, category.category_name);
            return category.Products;
        }


    }
}
