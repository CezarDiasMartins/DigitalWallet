using MediatR;
using System.Text.Json.Serialization;
using Transactions.Application.Interfaces;
using Transactions.Application.Responses;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Commands.Update;

public sealed class UpdateTransactionCommand : TransactionCommandBase, IRequest<GenericNoDataResponse>
{
    [JsonIgnore]
    public int Id { get; set; }

    public sealed class Handler(IRepository<Transaction> repository, IMapper mapper, ICategoryServiceClient client) : IRequestHandler<UpdateTransactionCommand, GenericNoDataResponse>
    {
        public async Task<GenericNoDataResponse> Handle(UpdateTransactionCommand request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Transação não encontrada.");

            if (!await client.ExistsAsync(request.CategoryId, cancellationToken))
                throw new KeyNotFoundException("Categoria não encontrada.");

            mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.UtcNow;

            await repository.SaveChangesAsync(cancellationToken);

            return new GenericNoDataResponse();
        }
    }
}