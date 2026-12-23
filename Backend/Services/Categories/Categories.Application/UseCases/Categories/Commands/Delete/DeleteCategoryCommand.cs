using MediatR;
using System.Text.Json.Serialization;
using Categories.Application.Interfaces;
using Categories.Application.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Commands.Delete;

public sealed class DeleteCategoryCommand : IRequest<GenericNoDataResponse>
{
    [JsonIgnore]
    public int Id { get; set; }

    public sealed class Handler(IRepository<Category> repository) : IRequestHandler<DeleteCategoryCommand, GenericNoDataResponse>
    {
        public async Task<GenericNoDataResponse> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Categoria não encontrada.");

            repository.Delete(entity);
            await repository.SaveChangesAsync(cancellationToken);

            return new GenericNoDataResponse();
        }
    }
}