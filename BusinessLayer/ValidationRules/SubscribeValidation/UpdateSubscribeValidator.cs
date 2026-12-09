using FluentValidation;
using DtoLayer.Dtos.SubscribeDto;

namespace BusinessLayer.ValidationRules.SubscribeValidation
{
    public class UpdateSubscribeValidator:AbstractValidator<UpdateSubscribeDto>
    {
        public UpdateSubscribeValidator()
        {
            RuleFor(x => x.SubscribeMail).NotEmpty().WithMessage("Mail alanı boş bırakılamaz.").EmailAddress().WithMessage("Geçersiz mail adresi.");
            RuleFor(x => x.SubscribeMail).MaximumLength(120).WithMessage("Mail alanı maksimum 120 karakter olabilir.").EmailAddress().WithMessage("Geçersiz mail adresi.");
            RuleFor(x => x.SubscribeMail).MinimumLength(12).WithMessage("Mail alanı minimum 12 karakter olabilir.").EmailAddress().WithMessage("Geçersiz mail adresi.");
        }
    }
}
