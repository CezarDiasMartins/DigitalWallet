using MediatR;
using Categories.Application.Interfaces;
using Categories.Application.Responses;
using Categories.Application.UseCases.Categories.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Queries.Get;

public sealed class GetCategoryByIdQuery : IRequest<GenericDataResponse<CategoryResponse>>
{
    public int Id { get; set; }

    public sealed class Handler(IRepository<Category> repository, IMapper mapper) : IRequestHandler<GetCategoryByIdQuery, GenericDataResponse<CategoryResponse>>
    {
        public async Task<GenericDataResponse<CategoryResponse>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await repository.GetByIdAsync(request.Id, cancellationToken)
                ?? throw new KeyNotFoundException("Categoria não encontrada.");

            return new GenericDataResponse<CategoryResponse>
            {
                Data = mapper.Map<CategoryResponse>(entity)
            };
        }
    }
}