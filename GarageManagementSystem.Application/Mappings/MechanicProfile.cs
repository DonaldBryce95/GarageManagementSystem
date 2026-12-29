using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class MechanicProfile : Profile
  {
    public MechanicProfile()
    {
      CreateMap<Mechanic, MechanicDto>();

      CreateMap<PagedResult<Mechanic>, PagedResult<MechanicDto>>();
    }
  }
}