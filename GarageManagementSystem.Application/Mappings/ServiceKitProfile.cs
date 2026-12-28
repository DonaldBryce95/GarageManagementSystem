using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class ServiceKitProfile : Profile
  {
    public ServiceKitProfile()
    {
      CreateMap<ServiceKit, ServiceKitDto>();

      CreateMap<CreateServiceKitDto, ServiceKit>();

      CreateMap<CreateServiceKitPartDto, ServiceKitPart>();

      CreateMap<ServiceKitPart, ServiceKitPartDto>().ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Part.ProductName)).ForMember(dest => dest.ProductNumber, opt => opt.MapFrom(src => src.Part.ProductNumber));

      CreateMap<BookingPart, ServiceKitPartDto>().ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Part.ProductName)).ForMember(dest => dest.ProductNumber, opt => opt.MapFrom(src => src.Part.ProductNumber));
    }
  }
}