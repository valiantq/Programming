using ObjectOrientedPractices.Model;

namespace ObjectOrientedPractices.Services;

/// <summary>
/// Предоставляет статические методы для работы с данными.
/// </summary>
public static class DataTools
{
    /// <summary>
    /// Возвращает список товаров, отфильтрованный с помощью заданного предиката.
    /// </summary>
    public static List<Item> GetFiltered(List<Item> items, Predicate<Item> predicate)
    {
        List<Item> result = [];
        foreach (Item item in items)
        {
            if (predicate(item))
            {
                result.Add(item);
            }
        }
        return result;
    }

    /// <summary>
    /// Возвращает отсортированную с помощью заданного делегата копию указанного списка.
    /// </summary>
    public static List<Item> GetSorted(List<Item> items, Func<Item, Item, int> comparison)
    {
        List<Item> newList = [.. items];
        for (int i = newList.Count - 1; i > 0 ; i--)
        {
            for (int j = 0; j < i; j++)
            {
                if (comparison(newList[j], newList[j + 1]) > 0)
                {
                    (newList[j], newList[j + 1]) = (newList[j + 1], newList[j]);
                }
            }
        }
        return newList;
    }
}
