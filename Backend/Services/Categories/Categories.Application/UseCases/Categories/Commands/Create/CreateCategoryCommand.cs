using MediatR;
using Categories.Application.Interfaces;
using Categories.Application.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Commands.Create;

public sealed class CreateCategoryCommand : CategoryCommandBase, IRequest<GenericNoDataResponse>
{
    public string Type { get; set; } = string.Empty;

    public sealed class Handler(IRepository<Category> repository, IMapper mapper) : IRequestHandler<CreateCategoryCommand, GenericNoDataResponse>
    {
        public async Task<GenericNoDataResponse> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = mapper.Map<Category>(request);
            entity.CreatedAt = DateTime.UtcNow;

            repository.Add(entity);
            await repository.SaveChangesAsync(cancellationToken);

            return new GenericNoDataResponse();
        }
    }
}