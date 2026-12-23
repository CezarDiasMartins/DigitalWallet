using FluentValidation;
using MediatR;
using Transactions.Application.Interfaces;
using Transactions.Application.Responses;
using Transactions.Application.UseCases.Transactions.Responses;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Queries.List;

public sealed class ListTransactionsQuery : IRequest<GenericListPagedResponse<TransactionResponse>>
{
    public int Page { get; set; } = 0;
    public int QuantityData { get; set; } = 10;

    public sealed class Handler(IRepository<Transaction> repository, IMapper mapper) : IRequestHandler<ListTransactionsQuery, GenericListPagedResponse<TransactionResponse>>
    {
        public async Task<GenericListPagedResponse<TransactionResponse>> Handle(ListTransactionsQuery request, CancellationToken cancellationToken)
        {
            var (data, totalData) = await repository.GetPagedAsync(request.Page, request.QuantityData, cancellationToken);

            return new GenericListPagedResponse<TransactionResponse>
            {
                Data = mapper.Map<List<TransactionResponse>>(data),
                Page = request.Page,
                QuantityData = request.QuantityData,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)request.QuantityData)
            };
        }
    }
}