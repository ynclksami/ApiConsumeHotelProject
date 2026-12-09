using DtoLayer.Dtos.MessageCategoryDto;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.ValidationRules.MessageCategoryValidation
{
    public class CreateMessageCategoryValidator : AbstractValidator<CreateMessageCategoryDto>
    {
        public CreateMessageCategoryValidator()
        {
            RuleFor(x => x.CategoryName).NotEmpty().WithMessage("Kategori adı boş bırakılamaz.");
            RuleFor(x => x.CategoryName).MaximumLength(50).WithMessage("Kategori adı maksimum 50 karakter olabilir");
            RuleFor(x => x.CategoryName).MinimumLength(8).WithMessage("Kategori adı minimum 8 karakter olmalıdır.");
        }
    }
}
