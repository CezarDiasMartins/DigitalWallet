using Mapster;
using Transactions.Application.UseCases.Transactions.Commands.Create;
using Transactions.Application.UseCases.Transactions.Commands.Update;
using Transactions.Application.UseCases.Transactions.Responses;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Mapper;

public sealed class TransactionMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateTransactionCommand, Transaction>()
            .IgnoreNonMapped(true)
            .Map(d => d.Title, s => s.Title.Trim())
            .Map(d => d.Value, s => s.Value)
            .Map(d => d.CategoryId, s => s.CategoryId);

        config.NewConfig<UpdateTransactionCommand, Transaction>()
            .IgnoreNonMapped(true)
            .Map(d => d.Title, s => s.Title.Trim())
            .Map(d => d.Value, s => s.Value)
            .Map(d => d.CategoryId, s => s.CategoryId);

        config.NewConfig<Transaction, TransactionResponse>();
    }
}