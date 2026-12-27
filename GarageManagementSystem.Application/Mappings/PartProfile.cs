using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class PartProfile : Profile
  {
    public PartProfile()
    {
      CreateMap<Part, PartDto>();

      CreateMap<CreatePartDto, Part>();
    }
  }
}