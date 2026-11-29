using AutoMapper;
using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.Text;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public class CategoryService : ICategoryService
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _repository;
        // יצירת מופע של UserRepository עם IUserRepository
        public CategoryService(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;

        }
        public async Task<ICollection<ProductDTO>> GetProductListByCategory(int id)
        {
            ICollection<Product> products=  await _repository.GetCategoryFromDb(id);
            return _mapper.Map<ICollection<ProductDTO>>(products);
        }

    }
}
