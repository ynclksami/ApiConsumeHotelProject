using DtoLayer.Dtos.AppUserDto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules.AppUserValidation
{
    public class UpdateAppUserValidator : AbstractValidator<UpdateAppUserDto>
    {
        public UpdateAppUserValidator()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("Kullanıcı adı alanı boş geçilemez");
            RuleFor(x => x.Name).NotEmpty().WithMessage("Ad alanı boş geçilemez");
            RuleFor(x => x.Surname).NotEmpty().WithMessage("Soyad alanı boş geçilemez");
            RuleFor(x => x.Mail).NotEmpty().WithMessage("Mail alanı boş geçilemez").EmailAddress().WithMessage("Geçersiz mail adresi.");

            RuleFor(x => x.PasswordConfirm).Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor");

            RuleFor(x => x.Username).MaximumLength(120).WithMessage("Kullanıcı adı alanı maksimum 120 karakter olmalıdır.");
            RuleFor(x => x.Username).MinimumLength(4).WithMessage("Kullanıcı adı alanı minimum 4 karakter olmalıdır.");

            RuleFor(x => x.Name).MaximumLength(25).WithMessage("Ad alanı maksimum 25 karakter olmalıdır.");
            RuleFor(x => x.Name).MinimumLength(2).WithMessage("Ad alanı minimum 2 karakter olmalıdır.");

            RuleFor(x => x.Surname).MaximumLength(30).WithMessage("Soyadı alanı maksimum 30 karakter olmalıdır.");
            RuleFor(x => x.Surname).MinimumLength(3).WithMessage("Soyadı alanı minimum 3 karakter olmalıdır.");

            RuleFor(x => x.Mail).MaximumLength(120).WithMessage("Mail alanı maksimum 120 karakter olmalıdır.");
            RuleFor(x => x.Mail).MinimumLength(12).WithMessage("Mail alanı minimum 12 karakter olmalıdır.");
        }
    }
}
