using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class VehicleProfile : Profile
  {
    public VehicleProfile()
    {
      CreateMap<Vehicle, VehicleDto>().ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Customer!.FirstName)).ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Customer!.LastName));

      CreateMap<PagedResult<Vehicle>, PagedResult<VehicleDto>>();

      CreateMap<CreateVehicleDto, Vehicle>();

      CreateMap<UpdateVehicleDto, Vehicle>();
    }
  }
}