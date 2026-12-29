using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class CustomerProfile : Profile
  {
    public CustomerProfile()
    {
      CreateMap<CreateCustomerDto, Customer>();

      CreateMap<UpdateCustomerDto, Customer>();

      CreateMap<Customer, CustomerDto>().ForMember(dest => dest.Vehicles, opt => opt.MapFrom(src => src.Vehicles));

      CreateMap<PagedResult<Customer>, PagedResult<CustomerDto>>();

      CreateMap<Vehicle, VehicleDto>();
    }
  }
}