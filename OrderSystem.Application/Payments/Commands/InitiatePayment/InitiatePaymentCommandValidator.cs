// OrderSystem.Application/Payments/Commands/InitiatePayment/InitiatePaymentCommandValidator.cs
namespace OrderSystem.Application.Payments.Commands.InitiatePayment;

using FluentValidation;

public class InitiatePaymentCommandValidator : AbstractValidator<InitiatePaymentCommand>
{
    public InitiatePaymentCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.CustomerEmail)
            .NotEmpty()
            .EmailAddress().WithMessage("A valid email is required.");
        RuleFor(x => x.CallbackUrl)
            .NotEmpty()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("A valid callback URL is required.");
        RuleFor(x => x.IdempotencyKey).NotEmpty();
    }
}