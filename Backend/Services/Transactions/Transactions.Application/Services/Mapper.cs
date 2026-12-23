using Mapster;
using Transactions.Application.Interfaces;

namespace Transactions.Application.Services;

public sealed class Mapper(TypeAdapterConfig configuration) : IMapper
{
    public TDestination Map<TDestination>(object source)
        => source.Adapt<TDestination>(configuration);

    public TDestination Map<TSource, TDestination>(TSource source, TDestination destination)
        => source.Adapt(destination, configuration);
}