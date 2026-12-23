using FluentValidation;

namespace Documents.API.Receipts;

public sealed class RequestReceiptCommandValidator : AbstractValidator<RequestReceiptCommand>
{
    public RequestReceiptCommandValidator()
    {
        RuleFor(x => x.TransactionId).GreaterThan(0);
    }
}