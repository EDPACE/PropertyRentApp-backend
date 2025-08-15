using AutoMapper;
using RentApp.Application.DTOs;
using RentApp.Application.Interfaces;
using RentApp.Domain.Entities;

namespace RentApp.Application.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();
        CreateMap<User, AuthResultDto.UserProfileDto>();

        // Property mappings
        CreateMap<Property, PropertyDto>()
            .ForMember(dest => dest.OwnerName, 
                opt => opt.MapFrom(src => src.Owner.Name));
        
        CreateMap<CreatePropertyDto, Property>();
        CreateMap<Property, PropertyDetailsDto>();

        // Booking mappings
        CreateMap<Booking, BookingDto>()
            .ForMember(dest => dest.UserName, 
                opt => opt.MapFrom(src => src.User.Name))
            .ForMember(dest => dest.PropertyName, 
                opt => opt.MapFrom(src => src.Property.Name));
        
        CreateMap<CreateBookingDto, Booking>();

        // Payment mappings
        CreateMap<Payment, PaymentDto>();

        // Review mappings
        CreateMap<Review, ReviewDto>()
            .ForMember(dest => dest.UserName, 
                opt => opt.MapFrom(src => src.User.Name))
            .ForMember(dest => dest.PropertyName, 
                opt => opt.MapFrom(src => src.Property.Name));
        
        CreateMap<CreateReviewDto, Review>();

        // Referral mappings
        CreateMap<Referral, ReferralDto>()
            .ForMember(dest => dest.ReferredUserName, 
                opt => opt.MapFrom(src => src.ReferredUser.Name));

        // Notification mappings
        CreateMap<Notification, NotificationDto>();
    }
}
