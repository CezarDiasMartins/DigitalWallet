using MediatR;
using Categories.Application.Interfaces;
using Categories.Application.Responses;
using Categories.Application.UseCases.Categories.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Queries.GetAll;

public sealed class GetCategoriesQuery : IRequest<GenericDataResponse<IEnumerable<CategoryResponse>>>
{
    public sealed class Handler(IRepository<Category> repository, IMapper mapper) : IRequestHandler<GetCategoriesQuery, GenericDataResponse<IEnumerable<CategoryResponse>>>
    {
        public async Task<GenericDataResponse<IEnumerable<CategoryResponse>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var entities = await repository.GetAllAsync(cancellationToken);

            return new GenericDataResponse<IEnumerable<CategoryResponse>>
            {
                Data = mapper.Map<List<CategoryResponse>>(entities)
            };
        }
    }
}