using BusinessLayer.Abstract;
using BusinessLayer.Concrete;
using BusinessLayer.ValidationRules.AboutValidation;
using BusinessLayer.ValidationRules.AppUserValidation;
using BusinessLayer.ValidationRules.BookingValidation;
using BusinessLayer.ValidationRules.ContactValidation;
using BusinessLayer.ValidationRules.GuestValidation;
using BusinessLayer.ValidationRules.LoginValidation;
using BusinessLayer.ValidationRules.MessageCategoryValidation;
using BusinessLayer.ValidationRules.RegisterValidation;
using BusinessLayer.ValidationRules.RoleValidation;
using BusinessLayer.ValidationRules.RoomValidation;
using BusinessLayer.ValidationRules.SendMessage;
using BusinessLayer.ValidationRules.ServiceValidation;
using BusinessLayer.ValidationRules.StaffValidation;
using BusinessLayer.ValidationRules.SubscribeValidation;
using BusinessLayer.ValidationRules.TestimonialValidation;
using BusinessLayer.ValidationRules.TutorialValidation;
using DataAccessLayer.Abstract;
using DataAccessLayer.EntityFramework;
using DtoLayer.Dtos.AboutDto;
using DtoLayer.Dtos.AppUserDto;
using DtoLayer.Dtos.BookingDto;
using DtoLayer.Dtos.ContactDto;
using DtoLayer.Dtos.GuestDto;
using DtoLayer.Dtos.LoginDto;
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
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessLayer.Container
{
    public static class Extensionss
    {
        public static void ContainerDependencies(this IServiceCollection services) //New leme için
        {
            services.AddScoped<IStaffDal, EfStaffDal>();
            services.AddScoped<IStaffService, StaffManager>();
            services.AddScoped<IRoomDal, EfRoomDal>();
            services.AddScoped<IRoomService, RoomManager>();
            services.AddScoped<IServiceDal, EfServiceDal>();
            services.AddScoped<IServiceService, ServiceManager>();
            services.AddScoped<ISubscribeDal, EfSubscribeDal>();
            services.AddScoped<ISubscribeService, SubscribeManager>();
            services.AddScoped<ITestimonialDal, EfTestimonialDal>();
            services.AddScoped<ITestimonialService, TestimonialManager>();
            services.AddScoped<IAboutDal, EfAboutDal>();
            services.AddScoped<IAboutService, AboutManager>();
            services.AddScoped<ITutorialDal, EfTutorialDal>();
            services.AddScoped<ITutorialService, TutorialManager>();
            services.AddScoped<IBookingDal, EfBookingDal>();
            services.AddScoped<IBookingService, BookingManager>();
            services.AddScoped<IContactDal, EfContactDal>();
            services.AddScoped<IContactService, ContactManager>();
            services.AddScoped<IGuestDal, EfGuestDal>();
            services.AddScoped<IGuestService, GuestManager>();
            services.AddScoped<ISendMessageDal, EfSendMessageDal>();
            services.AddScoped<ISendMessageService, SendMessageManager>();
            services.AddScoped<IMessageCategoryDal, EfMessageCategoryDal>();
            services.AddScoped<IMessageCategoryService, MessageCategoryManager>();
            services.AddScoped<IAppUserDal, EfAppUserDal>();
            services.AddScoped<IAppUserService, AppUserManager>();
        }
        public static void CustomValidator(this IServiceCollection services) //program.cs builder.Services.CustomValidator(); yazıldı.
        {
            services.AddTransient<IValidator<UpdateAboutDto>, UpdateAboutValidator>();

            services.AddTransient<IValidator<CreateBookingDto>, CreateBookingValidator>();
            services.AddTransient<IValidator<UpdateBookingDto>, UpdateBookingValidator>();

            services.AddTransient<IValidator<CreateContactDto>, CreateContactValidator>();
           
            services.AddTransient<IValidator<CreateGuestDto>, CreateGuestValidator>();
            services.AddTransient<IValidator<UpdateGuestDto>, UpdateGuestValidator>();

            services.AddTransient<IValidator<LoginDto>, CreateLoginValidator>();
            
            services.AddTransient<IValidator<RegisterDto>, CreateRegisterValidator>();
            
            services.AddTransient<IValidator<CreateRoomDto>, CreateRoomValidator>();
            services.AddTransient<IValidator<UpdateRoomDto>, UpdateRoomValidator>();
            
            services.AddTransient<IValidator<CreateSendMessageDto>, CreateSendMessageValidator>();
            
            services.AddTransient<IValidator<CreateServiceDto>, CreateServiceValidator>();
            services.AddTransient<IValidator<UpdateServiceDto>, UpdateServiceValidator>();
            
            services.AddTransient<IValidator<CreateStaffDto>, CreateStaffValidator>();
            services.AddTransient<IValidator<UpdateStaffDto>, UpdateStaffValidator>();
            
            services.AddTransient<IValidator<CreateSubscribeDto>, CreateSubscribeValidator>();
            services.AddTransient<IValidator<UpdateSubscribeDto>, UpdateSubscribeValidator>();
            
            services.AddTransient<IValidator<CreateTestimonialDto>, CreateTestimonialValidator>();
            services.AddTransient<IValidator<UpdateTestimonialDto>, UpdateTestimonialValidator>();
            
            services.AddTransient<IValidator<CreateTutorialDto>, CreateTutorialValidator>();
            services.AddTransient<IValidator<UpdateTutorialDto>, UpdateTutorialValidator>();
            
            services.AddTransient<IValidator<CreateMessageCategoryDto>, CreateMessageCategoryValidator>();
            services.AddTransient<IValidator<UpdateMessageCategoryDto>, UpdateMessageCategoryValidator>();
            
            services.AddTransient<IValidator<CreateRoleDto>, CreateRoleValidator>();
            services.AddTransient<IValidator<UpdateRoleDto>, UpdateRoleValidator>();
            
            services.AddTransient<IValidator<UpdateAppUserDto>, UpdateAppUserValidator>();
        }
    }
}
