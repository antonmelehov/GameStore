namespace Gamestore.Application.Common.Collections;

public static class CollectionExtensions
{
    public static void RemoveWhere<T>(this ICollection<T> source, Func<T, bool> predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(predicate);

        var toRemove = new List<T>();
        foreach (var item in source)
        {
            if (predicate(item))
            {
                toRemove.Add(item);
            }
        }

        foreach (var item in toRemove)
        {
            {
                source.Remove(item);
            }
        }
    }
}