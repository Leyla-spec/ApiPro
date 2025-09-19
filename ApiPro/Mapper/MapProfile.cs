using ApiPro.Dtos.CategoryDtos;
using ApiPro.Helper;
using AutoMapper;

namespace ApiPro.Mapper
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Product, ProductInCategoryReturnDto>();
            CreateMap<Category, CategoryReturnDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => "http://localhost:5112/images/" + src.ImageUrl))
                .ForMember(dest => dest.Products, opt => opt.MapFrom(src => src.Products));
            CreateMap<CategoryCreateDto, Category>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.File.SaveFile("images")));
            CreateMap<CategoryUpdateDto, Category>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.ImageUrl, opt =>
                {
                    opt.Condition(src => src.File != null);
                    opt.MapFrom(src => src.File.SaveFile("images/"));
                });
        }
    }
}
