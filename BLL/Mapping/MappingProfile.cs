using DAL.Data;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;

namespace BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User
            CreateMap<User, UserDto>();
            CreateMap<UserPostDto, User>()
                .ForMember(d => d.PasswordHash, o => o.MapFrom(s => s.Password))
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.ChargingStations, o => o.Ignore())
                .ForMember(d => d.Bookings, o => o.Ignore())
                .ForMember(d => d.Image, o => o.Ignore());
            CreateMap<UserUpdateDto, User>()
                .ForMember(d => d.Image, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Email, o => o.Ignore())
                .ForMember(d => d.PasswordHash, o => o.Ignore())
                .ForMember(d => d.ChargingStations, o => o.Ignore())
                .ForMember(d => d.Bookings, o => o.Ignore());

            // ConnectorType
            CreateMap<ConnectorType, ConnectorTypeDto>().ReverseMap()
                .ForMember(d => d.Id, o => o.Ignore());

            // ChargingStation: Entity -> Dto
            CreateMap<ChargingStation, ChargingStationDto>()
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.HouseNumber, o => o.MapFrom(s => s.Address.HouseNumber))
                .ForMember(d => d.PowerKw, o => o.MapFrom(s => s.ConnectorType.PowerKw))
                .ForMember(d => d.PricePerHour, o => o.MapFrom(s => s.ConnectorType.PricePerHour));

            // ChargingStation: Dto -> Entity
            CreateMap<ChargingStationPostDto, ChargingStation>()
                .ForPath(d => d.Address.City, o => o.MapFrom(s => s.City))
                .ForPath(d => d.Address.Street, o => o.MapFrom(s => s.Street))
                .ForPath(d => d.Address.HouseNumber, o => o.MapFrom(s => s.HouseNumber))
                .ForMember(d => d.Image, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.ConnectorType, o => o.Ignore())
                .ForMember(d => d.Bookings, o => o.Ignore());

            CreateMap<ChargingStationUpdateDto, ChargingStation>()
                .ForPath(d => d.Address.City, o => o.MapFrom(s => s.City))
                .ForPath(d => d.Address.Street, o => o.MapFrom(s => s.Street))
                .ForPath(d => d.Address.HouseNumber, o => o.MapFrom(s => s.HouseNumber))
                .ForMember(d => d.Image, o => o.Ignore())
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.UserId, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.ConnectorType, o => o.Ignore())
                .ForMember(d => d.Barcode, o => o.Ignore())
                .ForMember(d => d.Bookings, o => o.Ignore());

            // Booking
            CreateMap<Booking, BookingDto>();
            CreateMap<BookingPostDto, Booking>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.ChargingStation, o => o.Ignore())
                .ForMember(d => d.ActualStartTime, o => o.Ignore())
                .ForMember(d => d.ActualEndTime, o => o.Ignore())
                .ForMember(d => d.DeviationReport, o => o.Ignore());

            // DeviationReport
            CreateMap<DeviationReport, DeviationReportDto>();
            CreateMap<DeviationReportPostDto, DeviationReport>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.Booking, o => o.Ignore())
                .ForMember(d => d.ReportedByUser, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore())
                .ForMember(d => d.DeviationDuration, o => o.Ignore());
            CreateMap<DeviationReportUpdateDto, DeviationReport>()
                .ForMember(d => d.Id, o => o.Ignore())
                .ForMember(d => d.BookingId, o => o.Ignore())
                .ForMember(d => d.Booking, o => o.Ignore())
                .ForMember(d => d.ReportedByUserId, o => o.Ignore())
                .ForMember(d => d.ReportedByUser, o => o.Ignore())
                .ForMember(d => d.CreatedAt, o => o.Ignore());
        }
    }
}
