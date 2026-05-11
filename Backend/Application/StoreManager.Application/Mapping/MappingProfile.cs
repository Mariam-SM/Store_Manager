using AutoMapper;
using StoreManager.Application.CQRS.Products.Commands.ChangeProductStatus;
using StoreManager.Application.CQRS.Products.Commands.CreateProduct;
using StoreManager.Application.CQRS.Products.Commands.DeleteProduct;
using StoreManager.Application.CQRS.Products.Queries.GetAllProducts;
using StoreManager.Application.CQRS.ProductStatusHistories.Queries.GetAllProductStatusHistories;
using StoreManager.Application.Response.Product;
using StoreManager.Application.Response.Users;
using StoreManager.Domain.Entities;
using StoreManager.Domain.Models;

namespace StoreManager.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

            CreateMap<CreateProductCommand, Product>();
            CreateMap<ChangeProductStatusCommand, Product>();
            CreateMap<DeleteProductCommand, Product>();

            CreateMap<GetAllProductsQuery, Product>();

            CreateMap<Product, ProductResponseDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Id));

            CreateMap<ProductStatusHistory, ProductStatusHistoryResponseDto>()
                .ForMember(dest => dest.ProductName,
                           opt => opt.MapFrom(src => src.Product.Name));

            CreateMap<ProductStatusHistory, GetProductStatusHistoriesQuery>()
                .ForMember(dest => dest.ProductName,
                           opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.ProductId,
                           opt => opt.MapFrom(src => src.Product.Id))
                .ForMember(dest => dest.NewStatus,
                           opt => opt.MapFrom(src => src.Product.Status));

            // Identity

            //CreateMap<>

            CreateMap<ApplicationUser, UserResponse>()
                .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));
        }
    }
}
