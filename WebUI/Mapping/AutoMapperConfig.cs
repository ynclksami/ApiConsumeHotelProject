using AutoMapper;
using DtoLayer.Dtos.AboutDto;
using DtoLayer.Dtos.AppUserDto;
using DtoLayer.Dtos.BookingDto;
using DtoLayer.Dtos.ContactDto;
using DtoLayer.Dtos.GuestDto;
using DtoLayer.Dtos.MessageCategoryDto;
using DtoLayer.Dtos.RegisterDto;
using DtoLayer.Dtos.RoleDto;
using DtoLayer.Dtos.RoomDto;
using DtoLayer.Dtos.SendMessageDto;
using DtoLayer.Dtos.ServiceDto;
using DtoLayer.Dtos.StaffDto;
using DtoLayer.Dtos.SubscribeDto;
using DtoLayer.Dtos.TestimonialDto;
using DtoLayer.Dtos.TutorialDto;
using EntityLayer.Concrete;



namespace WebUI.Mapping
{
    public class AutoMapperConfig:Profile
    {
        public AutoMapperConfig()
        {
            CreateMap<CreateServiceDto, Service>().ReverseMap();
            CreateMap<UpdateServiceDto, Service>().ReverseMap();
            CreateMap<ServiceDto, Service>().ReverseMap();
            CreateMap<Last4StaffDto, Service>().ReverseMap();

            CreateMap<CreateTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<UpdateTestimonialDto, Testimonial>().ReverseMap();
            CreateMap<TestimonialDto, Testimonial>().ReverseMap();

            CreateMap<CreateRoomDto, Room>().ReverseMap();
            CreateMap<UpdateRoomDto, Room>().ReverseMap();
            CreateMap<RoomDto, Room>().ReverseMap();

            CreateMap<CreateStaffDto, Staff>().ReverseMap();
            CreateMap<UpdateStaffDto, Staff>().ReverseMap();
            CreateMap<StaffDto, Staff>().ReverseMap();

            CreateMap<CreateSubscribeDto, Subscribe>().ReverseMap();
            CreateMap<UpdateSubscribeDto, Subscribe>().ReverseMap();
            CreateMap<SubscribeDto, Subscribe>().ReverseMap();

            CreateMap<RegisterDto, AppUser>().ReverseMap();

            CreateMap<UpdateAboutDto, About>().ReverseMap();
            CreateMap<AboutDto, About>().ReverseMap();

            CreateMap<CreateTutorialDto, Tutorial>().ReverseMap();
            CreateMap<UpdateTutorialDto, Tutorial>().ReverseMap();
            CreateMap<TutorialDto, Tutorial>().ReverseMap();

            CreateMap<CreateBookingDto, Booking>().ReverseMap();
            CreateMap<UpdateBookingDto, Booking>().ReverseMap();
            CreateMap<BookingDto, Booking>().ReverseMap();
            CreateMap<Last6BookingDto, Booking>().ReverseMap();

            CreateMap<CreateContactDto, Contact>().ReverseMap();
            CreateMap<ContactDto, Contact>().ReverseMap();

            CreateMap<CreateSendMessageDto, SendMessage>().ReverseMap();
            CreateMap<SendMessageDto, SendMessage>().ReverseMap();

            CreateMap<CreateGuestDto, Guest>().ReverseMap();
            CreateMap<UpdateGuestDto, Guest>().ReverseMap();
            CreateMap<GuestDto, Guest>().ReverseMap();

            CreateMap<AppUserDto, AppUser>().ReverseMap();

            CreateMap<CreateMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<UpdateMessageCategoryDto, MessageCategory>().ReverseMap();
            CreateMap<MessageCategoryDto, MessageCategory>().ReverseMap();

            CreateMap<CreateRoleDto, AppRole>().ReverseMap();
            CreateMap<UpdateRoleDto, AppRole>().ReverseMap();
            CreateMap<RoleAssignDto, AppRole>().ReverseMap();
            CreateMap<UpdateAppUserDto, AppRole>().ReverseMap();
        }
    }
}
