using Mapster;
using Categories.Application.UseCases.Categories.Commands.Create;
using Categories.Application.UseCases.Categories.Commands.Update;
using Categories.Application.UseCases.Categories.Responses;
using Categories.Domain.Entities;

namespace Categories.Application.UseCases.Categories.Mapper;

public sealed class CategoryMapper : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateCategoryCommand, Category>()
            .IgnoreNonMapped(true)
            .Map(d => d.Name, s => s.Name.Trim())
            .Map(d => d.Type, s => s.Type);

        config.NewConfig<UpdateCategoryCommand, Category>()
            .IgnoreNonMapped(true)
            .Map(d => d.Name, s => s.Name.Trim())
            .Map(d => d.Type, s => s.Type);

        config.NewConfig<Category, CategoryResponse>();
    }
}
