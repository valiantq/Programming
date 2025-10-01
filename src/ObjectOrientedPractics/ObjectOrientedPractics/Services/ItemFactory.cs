using ObjectOrientedPractics.Model;
using System.Text.Json;

namespace ObjectOrientedPractics.Services;

public static class ItemFactory
{
    private static readonly List<Item> _items;

    public static Item GetRandomItem()
    {
        Random rand = new();
        Item item = _items[rand.Next(0, _items.Count)];

        return new Item
        {
            Name = item.Name,
            Cost = item.Cost,
            Info = item.Info,
            Category = item.Category
        };
    }

    static ItemFactory()
    {
        using FileStream fs = new("data\\random_items.json", FileMode.Open);
        _items = JsonSerializer.Deserialize<List<Item>>(fs) ??
            throw new JsonException("JSON с вариантами товаров для создания был считан неправильно");
    }
}
