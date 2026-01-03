using AutoMapper;
using ConfigarutionPorject.Entities;
using ConfigarutionPorject.Entities.DTOs.CagtegoryDtos;

namespace ConfigarutionPorject.Profiles
{
    public class BrandProfiles:Profile
    {
        public BrandProfiles()
        {
       CreateMap<Category,GetCategoryDto>();
            CreateMap<CreateCategoryDto,Category>().ForMember(dest=>dest.CreatedAt,opt=>opt.MapFrom(f=>DateTime.UtcNow));
            CreateMap<UpdateCategoryDto,Category>();

        }
    }
}
