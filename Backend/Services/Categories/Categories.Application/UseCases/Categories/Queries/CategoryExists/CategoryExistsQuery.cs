using MediatR;
using Categories.Application.Interfaces;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Queries.CategoryExists;

public sealed record CategoryExistsQuery(int CategoryId) : IRequest<bool>
{
    public sealed class Handler(IRepository<Category> repository) : IRequestHandler<CategoryExistsQuery, bool>
    {
        public Task<bool> Handle(CategoryExistsQuery request, CancellationToken cancellationToken)
        {
            return repository.AnyAsync(x => x.Id == request.CategoryId, cancellationToken);
        }
    }
}