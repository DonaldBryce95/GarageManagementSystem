using AutoMapper;
using GarageManagementSystem.Application.Dtos;
using GarageManagementSystem.Domain.Entities;

namespace GarageManagementSystem.Application.Mappings
{
  public class MechanicTaskProfile : Profile
  {
    public MechanicTaskProfile()
    {
      CreateMap<MechanicTask, MechanicTaskDto>().ForMember(dest => dest.Model, opt => opt.MapFrom(src => src.Booking!.Vehicle!.Model)).ForMember(dest => dest.Make, opt => opt.MapFrom(src => src.Booking!.Vehicle!.Make)).ForMember(dest => dest.Registration, opt => opt.MapFrom(src => src.Booking!.Vehicle!.RegistrationNumber)).ForMember(dest => dest.AppointmentDate, opt => opt.MapFrom(src => src.Booking!.AppointmentDate)).ForMember(dest => dest.BookingStatus, opt => opt.MapFrom(src => src.Booking!.BookingStatus)).ForMember(dest => dest.BookingType, opt => opt.MapFrom(src => src.Booking!.BookingType));
    }
  }
}