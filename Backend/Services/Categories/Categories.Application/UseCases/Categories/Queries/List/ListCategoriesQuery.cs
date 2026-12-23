using FluentValidation;
using MediatR;
using Categories.Application.Interfaces;
using Categories.Application.Responses;
using Categories.Application.UseCases.Categories.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Queries.List;

public sealed class ListCategoriesQuery : IRequest<GenericListPagedResponse<CategoryResponse>>
{
    public int Page { get; set; } = 0;
    public int QuantityData { get; set; } = 10;

    public sealed class Handler(IRepository<Category> repository, IMapper mapper) : IRequestHandler<ListCategoriesQuery, GenericListPagedResponse<CategoryResponse>>
    {
        public async Task<GenericListPagedResponse<CategoryResponse>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
        {
            var (data, totalData) = await repository.GetPagedAsync(request.Page, request.QuantityData, cancellationToken);

            return new GenericListPagedResponse<CategoryResponse>
            {
                Data = mapper.Map<List<CategoryResponse>>(data),
                Page = request.Page,
                QuantityData = request.QuantityData,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)request.QuantityData)
            };
        }
    }
}