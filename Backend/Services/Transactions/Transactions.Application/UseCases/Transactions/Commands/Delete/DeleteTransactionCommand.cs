using MediatR;
using System.Text.Json.Serialization;
using Transactions.Application.Interfaces;
using Transactions.Application.Responses;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Commands.Delete;

public sealed class DeleteTransactionCommand : IRequest<GenericNoDataResponse>
{
    [JsonIgnore]
    public int Id { get; set; }

    public sealed class Handler(IRepository<Transaction> repository) : IRequestHandler<DeleteTransactionCommand, GenericNoDataResponse>
    {
        public async Task<GenericNoDataResponse> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Transação não encontrada.");

            repository.Delete(entity);
            await repository.SaveChangesAsync(cancellationToken);

            return new GenericNoDataResponse();
        }
    }
}