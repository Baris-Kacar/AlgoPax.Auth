using Shared.Kernel.AlgoPax.Mapper.Abstractions;
using System.Reflection;

namespace Shared.Kernel.AlgoPax.Mapper;

public class AlgoPaxMapper : IAlgoPaxMapper
{
    public TDestination Map<TSource, TDestination>(TSource source)
    {
        if (source == null)
            return default!;

        var destType = typeof(TDestination);
        var srcType = typeof(TSource);

        if (IsRecord(destType))
            return MapRecord<TSource, TDestination>(source, srcType, destType);

        var destinationObject = Activator.CreateInstance<TDestination>();

        foreach (var sourceProperty in srcType.GetProperties())
        {
            var destProp = destType.GetProperty(
                sourceProperty.Name,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (destProp is null || !destProp.CanWrite)
                continue;

            var srcValue = sourceProperty.GetValue(source);
            var srcPropType = sourceProperty.PropertyType;

            if (srcValue == null || destProp.PropertyType.IsAssignableFrom(srcPropType))
            {
                destProp.SetValue(destinationObject, srcValue);
            }
        }

        return destinationObject!;
    }


    private static bool IsRecord(Type type)
    {
        return type.GetMethod("PrintMembers", BindingFlags.Instance | BindingFlags.NonPublic) != null;
    }


    private static TDestination MapRecord<TSource, TDestination>(
        TSource source,
        Type srcType,
        Type destType)
    {
        var ctor = destType.GetConstructors().FirstOrDefault();
        if (ctor == null)
            throw new InvalidOperationException($"Record {destType.Name} has no constructor.");

        var ctorParams = ctor.GetParameters();
        var args = new object?[ctorParams.Length];

        foreach (var (p, i) in ctorParams.Select((p, i) => (p, i)))
        {
            var srcProp = srcType.GetProperty(
                p.Name!,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

            if (srcProp == null)
            {
                if (IsRequiredParameter(p))
                {
                    throw new InvalidOperationException(
                        $"Mapping {srcType.Name} -> {destType.Name}: Required constructor parameter '{p.Name}' (type {p.ParameterType.Name}) has no matching source property.");
                }
                args[i] = GetDefault(p.ParameterType);
                continue;
            }

            var srcValue = srcProp.GetValue(source);

            if (srcValue != null && p.ParameterType.IsAssignableFrom(srcProp.PropertyType))
            {
                args[i] = srcValue;
            }
            else if (srcValue == null && IsRequiredParameter(p))
            {
                throw new InvalidOperationException(
                    $"Mapping {srcType.Name} -> {destType.Name}: Required constructor parameter '{p.Name}' (type {p.ParameterType.Name}) has null source value.");
            }
            else
            {
                args[i] = GetDefault(p.ParameterType);
            }
        }

        return (TDestination)ctor.Invoke(args)!;
    }

    private static bool IsRequiredParameter(ParameterInfo parameter)
    {
        var isNullable = Nullable.GetUnderlyingType(parameter.ParameterType) != null;
        var isReferenceType = !parameter.ParameterType.IsValueType;
        var hasDefaultValue = parameter.HasDefaultValue;

        if (parameter.ParameterType.IsValueType && !isNullable && !hasDefaultValue)
            return true;

        if (parameter.GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.RequiredAttribute), false).Any())
            return true;

        return false;
    }

    private static object? GetDefault(Type t)
        => t.IsValueType ? Activator.CreateInstance(t) : null;
}
