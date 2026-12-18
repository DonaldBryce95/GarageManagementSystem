using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class BookingProfile : Profile
  {
    public BookingProfile()
    {
      CreateMap<Booking, BookingDto>();
    }
  }
}