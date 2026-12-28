using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class BookingProfile : Profile
  {
    public BookingProfile()
    {
      CreateMap<Booking, BookingDto>().ForMember(dest => dest.MechanicTaskStatus, opt => opt.MapFrom(src => src.MechanicTasks.Select(mt => (MechanicTaskStatus?)mt.Status).FirstOrDefault()));

      CreateMap<Booking, WeeklyBookingDto>().ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Mechanic!.FirstName)).ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.Mechanic!.LastName));
    }
  }
}