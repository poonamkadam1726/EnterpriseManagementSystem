using AutoMapper;
using EnterpriseManagementSystem.Application.DTOs;
using EnterpriseManagementSystem.Domain.Entities;

namespace EnterpriseManagementSystem.Application.Mappings
{
    public class ProductMapping :Profile
    {
        public ProductMapping() 
        {
            CreateMap<Product, ProductDTO>();
            CreateMap<ProductDTO, Product>();
        }
    }
}
