// OrderSystem.Application/Orders/Commands/CancelOrder/CancelOrderCommandValidator.cs
namespace OrderSystem.Application.Orders.Commands.CancelOrder;

using FluentValidation;

public class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.RequestedBy).NotEmpty();
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("Cancellation reason is required.")
            .MaximumLength(500);
    }
}