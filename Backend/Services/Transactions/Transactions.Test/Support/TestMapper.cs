using Mapster;
using Transactions.Application.Interfaces;
using Transactions.Application.UseCases.Transactions.Mapper;

namespace Transactions.Test.Support;

internal static class TestMapper
{
    public static IMapper Create()
    {
        var config = new TypeAdapterConfig();
        new TransactionMapper().Register(config);

        return new Application.Services.Mapper(config);
    }
}