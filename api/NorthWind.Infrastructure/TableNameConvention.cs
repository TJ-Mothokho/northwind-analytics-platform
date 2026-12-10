using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace NorthWind.Infrastructure;

/// <summary>
/// Works out a table name for an entity when none is supplied explicitly.
/// A <see cref="TableAttribute"/> on the entity wins; otherwise the entity name is pluralised
/// (Category -> Categories, Order -> Orders).
/// </summary>
internal static class TableNameConvention
{
    public static string For(Type entityType)
    {
        return entityType.GetCustomAttribute<TableAttribute>()?.Name ?? Pluralize(entityType.Name);
    }

    private static string Pluralize(string name)
    {
        if (name.Length > 1 && name.EndsWith('y') && !"aeiou".Contains(char.ToLowerInvariant(name[^2])))
        {
            return string.Concat(name.AsSpan(0, name.Length - 1), "ies");
        }

        if (name.EndsWith('s') || name.EndsWith('x') || name.EndsWith("ch") || name.EndsWith("sh"))
        {
            return name + "es";
        }

        return name + "s";
    }
}
