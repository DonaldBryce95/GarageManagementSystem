using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class MechanicTaskProfile : Profile
  {
    public MechanicTaskProfile()
    {
      CreateMap<MechanicTask, MechanicTaskDto>();
    }
  }
}