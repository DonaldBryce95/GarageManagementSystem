using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class VehicleProfile : Profile
  {
    public VehicleProfile()
    {
      CreateMap<Vehicle, VehicleDto>();

      CreateMap<CreateVehicleDto, Vehicle>();

      CreateMap<UpdateVehicleDto, Vehicle>();
    }
  }
}