using MediatR;
using Transactions.Application.Interfaces;
using Transactions.Application.Responses;
using Transactions.Application.UseCases.Transactions.Responses;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Queries.GetAll;

public sealed class GetTransactionsQuery : IRequest<GenericDataResponse<IEnumerable<TransactionResponse>>>
{
    public sealed class Handler(IRepository<Transaction> repository, IMapper mapper) : IRequestHandler<GetTransactionsQuery, GenericDataResponse<IEnumerable<TransactionResponse>>>
    {
        public async Task<GenericDataResponse<IEnumerable<TransactionResponse>>> Handle(GetTransactionsQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.GetAllAsync(cancellationToken);

            return new GenericDataResponse<IEnumerable<TransactionResponse>>
            {
                Data = mapper.Map<List<TransactionResponse>>(entities)
            };
        }
    }
}