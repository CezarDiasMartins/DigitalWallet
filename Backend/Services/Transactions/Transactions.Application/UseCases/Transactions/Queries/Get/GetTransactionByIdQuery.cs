using MediatR;
using Transactions.Application.Interfaces;
using Transactions.Application.Responses;
using Transactions.Application.UseCases.Transactions.Responses;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Queries.Get;

public sealed class GetTransactionByIdQuery : IRequest<GenericDataResponse<TransactionResponse>>
{
    public int Id { get; set; }

    public sealed class Handler(IRepository<Transaction> repository, IMapper mapper) : IRequestHandler<GetTransactionByIdQuery, GenericDataResponse<TransactionResponse>>
    {
        public async Task<GenericDataResponse<TransactionResponse>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Transação não encontrada.");

            return new GenericDataResponse<TransactionResponse>
            {
                Data = mapper.Map<TransactionResponse>(entity)
            };
        }
    }
}