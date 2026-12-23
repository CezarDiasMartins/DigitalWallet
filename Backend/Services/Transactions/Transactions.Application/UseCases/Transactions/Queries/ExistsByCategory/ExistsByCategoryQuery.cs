using MediatR;
using Transactions.Application.Interfaces;
using Transactions.Domain.Entities;

namespace Transactions.Application.UseCases.Transactions.Queries.ExistsByCategory;

public sealed record ExistsByCategoryQuery(int CategoryId) : IRequest<bool>
{
    public sealed class Handler(IRepository<Transaction> repository) : IRequestHandler<ExistsByCategoryQuery, bool>
    {
        public Task<bool> Handle(ExistsByCategoryQuery request, CancellationToken cancellationToken)
        {
            return repository.AnyAsync(x => x.CategoryId == request.CategoryId, cancellationToken);
        }
    }
}