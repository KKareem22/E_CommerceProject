using AutoMapper;
using E_CommerceProject.Application.Dtos.Produts;
using E_CommerceProject.Domain.Entites.Products;

namespace E_CommerceProject.Application.Profiles
{
    internal class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<ProductBrand, BrandDto>();
            CreateMap<ProductType, TypeDto>();
            CreateMap<Product, ProductDto>().
                ForMember(det => det.ProductBrand, opt => opt.MapFrom(src => src.Brand.Name))
                .ForMember(det => det.ProductType, opt => opt.MapFrom(src => src.Type.Name))
                .ForMember(det=>det.PictureUrl,opt=>opt.MapFrom<PictureUrlResolver>());
        }
    }
}
