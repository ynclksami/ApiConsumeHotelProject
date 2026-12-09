using DtoLayer.Dtos.SubscribeDto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules.SubscribeValidation
{
    public class CreateSubscribeValidator : AbstractValidator<CreateSubscribeDto>
    {
        public CreateSubscribeValidator()
        {
            RuleFor(x => x.SubscribeMail).NotEmpty().WithMessage("Mail alanı boş bırakılamaz.").EmailAddress().WithMessage("Geçersiz mail adresi.");
            RuleFor(x => x.SubscribeMail).MaximumLength(120).WithMessage("Mail alanı maksimum 120 karakter olabilir.").EmailAddress().WithMessage("Geçersiz mail adresi.");
            RuleFor(x => x.SubscribeMail).MinimumLength(12).WithMessage("Mail alanı minimum 12 karakter olabilir.").EmailAddress().WithMessage("Geçersiz mail adresi.");
        }
    }
}
