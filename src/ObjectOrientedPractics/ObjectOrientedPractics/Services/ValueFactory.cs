using ObjectOrientedPractices.Model;
using System.Text.Json;

namespace ObjectOrientedPractices.Services;

/// <summary>
/// Предоставляет статические функции для генерации случайных объектов
/// классов Item, Customer, Address.
/// </summary>
public static class ValueFactory
{
    private static readonly List<Item> _items;

    private static readonly string[] _fullNames = 
    [
        "Ivanov Aleksandr Sergeevich",
        "Petrova Ekaterina Viktorovna",
        "Sidorov Mikhail Petrovich",
        "Kuznetsova Olga Ivanovna",
        "Smirnov Dmitriy Alekseevich",
        "Vasilyeva Anna Dmitrievna",
        "Popov Sergey Vladimirovich",
        "Fedorova Maria Aleksandrovna",
        "Morozov Andrey Igorevich",
        "Novikova Elena Sergeevna",
        "Volkov Pavel Nikolaevich",
        "Alekseyeva Irina Petrovna",
        "Lebedev Aleksey Viktorovich",
        "Kozlova Natalya Andreevna",
        "Sokolov Viktor Mikhaylovich",
        "Orlova Tatiana Vladimirovna",
        "Nikitin Igor Sergeevich",
        "Zakharova Yuliya Aleksandrovna",
        "Borisov Artem Dmitrievich",
        "Kiseleva Svetlana Igorevna",
        "Grigoriev Maksim Anatolyevich",
        "Tikhonova Olga Nikolayevna",
        "Komarov Vladislav Petrovich",
        "Filippova Anastasia Viktorovna",
        "Dmitriev Roman Olegovich"
    ];

    private static readonly string[][] _countriesCitiesStreets =
    [
        ["Russia", "Moscow", "Lenina"],
        ["Russia", "Saint Petersburg", "Nевский проспект"],
        ["USA", "New York", "Broadway"],
        ["France", "Paris", "Champs-Elysees"],
        ["Germany", "Berlin", "Unter den Linden"],
        ["Italy", "Rome", "Via del Corso"],
        ["Spain", "Madrid", "Gran Via"],
        ["China", "Beijing", "Wangfujing Dajie"],
        ["Japan", "Tokyo", "Shinjuku Avenue"],
        ["Canada", "Toronto", "Yonge Street"],
        ["Australia", "Sydney", "George Street"],
        ["Brazil", "Rio de Janeiro", "Avenida Atlântica"],
        ["India", "Delhi", "Janpath Road"],
        ["Mexico", "Mexico City", "Avenida Reforma"],
        ["Argentina", "Buenos Aires", "Calle Florida"],
        ["United Kingdom", "London", "Oxford Street"],
        ["Sweden", "Stockholm", "Drottninggatan"],
        ["Norway", "Oslo", "Karl Johans Gate"],
        ["Denmark", "Copenhagen", "Strøget"],
        ["Finland", "Helsinki", "Aleksanterinkatu"],
        ["Poland", "Warsaw", "Krakowskie Przedmieście"],
        ["Hungary", "Budapest", "Váci utca"],
        ["Romania", "Bucharest", "Calea Victoriei"],
        ["Bulgaria", "Sofia", "Tsar Osvoboditel Boulevard"],
        ["Turkey", "Istanbul", "Istiklal Caddesi"],
        ["Israel", "Tel Aviv", "Ben Yehuda Street"],
        ["Egypt", "Cairo", "Tahrir Square"],
        ["South Africa", "Johannesburg", "Paul Kruger Street"],
        ["Kenya", "Nairobi", "Uhuru Highway"],
        ["Morocco", "Marrakech", "Jemaa el-Fna"]
    ];

    /// <summary>
    /// Возвращает объект товара со случайными значениями.
    /// </summary>
    public static Item GetRandomItem()
    {
        Random rand = new();
        Item item = _items[rand.Next(_items.Count)];

        return new Item
        {
            Name = item.Name,
            Cost = item.Cost,
            Info = item.Info,
            Category = item.Category
        };
    }

    /// <summary>
    /// Возвращает объект покупателя со случайными значениями.
    /// </summary>
    public static Customer GetRandomCustomer()
    {
        Random rand = new();
        return new Customer
        {
            FullName = _fullNames[rand.Next(_fullNames.Length)],
            Address = GetRandomAddress(),
        };
    }

    /// <summary>
    /// Возвращает объект адреса со случайными значениями.
    /// </summary>
    public static Address GetRandomAddress()
    {
        Random rand = new();
        string[] countryCityStreet = _countriesCitiesStreets[rand.Next(_countriesCitiesStreets.Length)];

        string building = rand.Next(100).ToString();
        int complexBuildingNumberChance = rand.Next(100);
        if (complexBuildingNumberChance > 80)
        {
            building += "стр. " + rand.Next(6);
        }
        else if(complexBuildingNumberChance > 60)
        {
            building += "/" + rand.Next(6);
        }

        return new Address
        {
            Index = rand.Next(100000, 1000000),
            Country = countryCityStreet[0],
            City = countryCityStreet[1],
            Street = countryCityStreet[2],
            Building = building,
            Apartment = rand.Next(300).ToString()
        };
    }

    /// <summary>
    /// Инициализирует массив товаров для создания.
    /// </summary>
    /// <exception cref="JsonException"></exception>
    static ValueFactory()
    {
        using FileStream fs = new("data\\random_items.json", FileMode.Open);
        _items = JsonSerializer.Deserialize<List<Item>>(fs) ??
            throw new JsonException("JSON с вариантами товаров для создания был считан неправильно");
    }
}
