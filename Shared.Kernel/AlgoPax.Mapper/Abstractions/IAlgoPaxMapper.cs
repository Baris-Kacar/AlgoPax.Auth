namespace Shared.Kernel.AlgoPax.Mapper.Abstractions;

public interface IAlgoPaxMapper
{
    TDestination Map<TSource, TDestination>(TSource source);
}
