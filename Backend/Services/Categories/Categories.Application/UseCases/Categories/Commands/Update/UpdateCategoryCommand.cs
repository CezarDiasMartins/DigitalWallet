using MediatR;
using System.Text.Json.Serialization;
using Categories.Application.Interfaces;
using Categories.Application.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Commands.Update;

public sealed class UpdateCategoryCommand : CategoryCommandBase, IRequest<GenericNoDataResponse>
{
    [JsonIgnore]
    public int Id { get; set; }

    public sealed class Handler(IRepository<Category> repository, IMapper mapper) : IRequestHandler<UpdateCategoryCommand, GenericNoDataResponse>
    {
        public async Task<GenericNoDataResponse> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Categoria não encontrada.");

            mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.UtcNow;

            await repository.SaveChangesAsync(cancellationToken);

            return new GenericNoDataResponse();
        }
    }
}