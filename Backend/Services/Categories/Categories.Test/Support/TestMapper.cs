using Mapster;
using Categories.Application.Interfaces;
using Categories.Application.UseCases.Categories.Mapper;

namespace Categories.Test.Support;

internal static class TestMapper
{
    public static IMapper Create()
    {
        var config = new TypeAdapterConfig();
        new CategoryMapper().Register(config);

        return new Categories.Application.Services.Mapper(config);
    }
}