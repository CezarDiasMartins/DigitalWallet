namespace Transactions.Application.UseCases.Transactions.Commands;

public abstract class TransactionCommandBase
{
    public string Title { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public int CategoryId { get; set; }
}