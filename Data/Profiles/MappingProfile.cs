using AutoMapper;
using EFP48.Data.Entity;
using EFP48.Data.Profiles.ProductProfiles;

namespace EFP48.Data.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductCardDetailedProfile>()
                .ForMember(dest => dest.CategoryName, opt =>
                {
                    opt.MapFrom((src, dest, destMember, context) =>
                    {
                        if (src.Category is null) return "no-category";
                        return src.Category.Name;
                    });
                })
                .ForMember(dest => dest.BrandName, opt =>
                {
                    opt.MapFrom((src, dest, destMember, context) =>
                    {
                        if (src.Brand is null) return "no-brand";
                        return src.Brand.Name;
                    });
                });
        }
    }
}
