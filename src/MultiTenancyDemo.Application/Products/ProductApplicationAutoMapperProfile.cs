using AutoMapper;

namespace MultiTenancyDemo.Products
{
    public class ProductApplicationAutoMapperProfile : Profile
    {
        public ProductApplicationAutoMapperProfile()
        {
            CreateMap<Product, ProductDto>();
        }
    }
}
