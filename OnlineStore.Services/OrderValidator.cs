using FluentValidation;
using OnlineStore.Domain.Entities;

namespace OnlineStore.Services;

public class OrderValidator : AbstractValidator<Order>
{
    public OrderValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty().WithMessage("Имя обязательно для заполнения.");
        
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен.")
            .EmailAddress();
        
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефон обязателен.")
            .Matches(@"^\+?[0-9]{10,15}$");
        
        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Адрес обязателен для заполнения.");
    }
}
