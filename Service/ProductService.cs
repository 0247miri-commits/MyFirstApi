using AutoMapper;
using Entities;
using Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;
using static Service.DTOs.StoreDTOs;

namespace Service
{
    public class ProductService : IProductService
    {
        private readonly IMapper _mapper;

        private readonly IProductRepository _repository;
        // יצירת מופע של UserRepository עם IUserRepository
        public ProductService(IProductRepository repository,IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;

        }


        public async Task<(List<ProductDTO> Items, int TotalCount)> GetProducts (int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            (List<Product> Items, int TotalCount) products =  await _repository.getProducts(position, skip, desc, minPrice, maxPrice, categoryIds);
            
            var items = _mapper.Map<List<ProductDTO>>(products.Items);
            return (items, products.TotalCount);

        }


    }
}