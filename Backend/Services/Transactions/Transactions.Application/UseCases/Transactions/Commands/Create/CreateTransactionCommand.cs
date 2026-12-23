using MediatR;
using Transactions.Application.Interfaces;
using Transactions.Application.Responses;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Commands.Create;

public sealed class CreateTransactionCommand : TransactionCommandBase, IRequest<GenericNoDataResponse>
{
    public sealed class Handler(IRepository<Transaction> repository, IMapper mapper, ICategoryServiceClient client) : IRequestHandler<CreateTransactionCommand, GenericNoDataResponse>
    {
        public async Task<GenericNoDataResponse> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
        {
            if (!await client.ExistsAsync(request.CategoryId, cancellationToken))
                throw new KeyNotFoundException("Categoria não encontrada.");

            var entity = mapper.Map<Transaction>(request);
            entity.CreatedAt = DateTime.UtcNow;

            repository.Add(entity);
            await repository.SaveChangesAsync(cancellationToken);

            return new GenericNoDataResponse();
        }
    }
}