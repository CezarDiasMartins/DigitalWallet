using MediatR;
using System.Text.Json.Serialization;
using Categories.Application.Exceptions;
using Categories.Application.Interfaces;
using Categories.Application.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Commands.Delete;

public sealed class DeleteCategoryCommand : IRequest<GenericNoDataResponse>
{
    [JsonIgnore]
    public int Id { get; set; }

    public sealed class Handler(IRepository<Category> repository, ITransactionServiceClient client) : IRequestHandler<DeleteCategoryCommand, GenericNoDataResponse>
    {
        public async Task<GenericNoDataResponse> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Categoria não encontrada.");

            if (await client.ExistsByCategoryAsync(request.Id, cancellationToken))
                throw new ConflictException("Não é possível excluir uma categoria vinculada a uma ou mais transações.");

            repository.Delete(entity);
            await repository.SaveChangesAsync(cancellationToken);

            return new GenericNoDataResponse();
        }
    }
}