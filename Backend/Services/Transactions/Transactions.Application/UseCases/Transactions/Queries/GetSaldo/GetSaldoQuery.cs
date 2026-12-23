using MediatR;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Queries.GetSaldo;

public sealed class GetSaldoQuery : IRequest<decimal>
{
    public sealed class Handler(IRepository<Transaction> repository, ICategoryServiceClient client) : IRequestHandler<GetSaldoQuery, decimal>
    {
        public async Task<decimal> Handle(GetSaldoQuery request, CancellationToken cancellationToken)
        {
            var transactions = await repository.GetAllAsync(cancellationToken);
            if (transactions.Count == 0)
                return 0m;

            var types = await client.GetTypesAsync(cancellationToken);
            decimal saldo = 0;

            foreach (var group in transactions.GroupBy(x => x.CategoryId))
            {
                var total = group.Sum(x => x.Value);
                saldo += types.GetValueOrDefault(group.Key) switch
                {
                    "E" => total,
                    "S" => -total,
                    _ => throw new HttpRequestException("Categoria ausente ou com tipo inválido.")
                };
            }

            return saldo;
        }
    }
}