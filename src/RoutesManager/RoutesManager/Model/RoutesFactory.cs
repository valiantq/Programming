namespace RoutesManager.Model;

/// <summary>
/// Предоставляет статические методы для создания случайных маршрутов.
/// </summary>
public static class RoutesFactory
{
    private static readonly Random Random = new();

    /// <summary>
    /// Словарь, в ключах которого страны, а в значениях - списки городов.
    /// </summary>
    private static readonly Dictionary<string, List<string>> Countries = new()
    {
        {"Россия",    ["Москва", "Санкт-Петербург", "Новосибирск", "Екатеринбург", "Нижний Новгород"]},
        {"Канада",    ["Торонто", "Монреаль", "Ванкувер", "Калгари", "Оттава"]},
        {"Китай",     ["Пекин", "Шанхай", "Гуанчжоу", "Шэньчжэнь", "Чэнду"]},
        {"США",       ["Нью-Йорк", "Лос-Анджелес", "Чикаго", "Хьюстон", "Финикс"]},
        {"Бразилия",  ["Сан-Паулу", "Рио-де-Жанейро", "Бразилиа", "Салвадор", "Форталеза"]},
        {"Австралия", ["Сидней", "Мельбурн", "Брисбен", "Перт", "Аделаида"]},
        {"Индия",     ["Мумбаи", "Дели", "Бангалор", "Хайдарабад", "Ченнаи"]},
        {"Аргентина", ["Буэнос-Айрес", "Кордова", "Росарио", "Мендоса", "Ла-Плата"]},
        {"Казахстан", ["Алматы", "Астана", "Шымкент", "Караганда", "Актобе"]},
        {"Алжир",     ["Алжир", "Оран", "Константина", "Аннаба", "Блида"]}
    };

    /// <summary>
    /// Создает случайный маршрут с произвольными параметрами.
    /// </summary>
    /// <returns>Объект <see cref="Route"/>, представляющий случайный маршрут.</returns>
    public static Route RandomRoute()
    {
        RouteType type = Random.Next(2) == 0 ? 
            RouteType.International : RouteType.Internal;
        string country1 = RandomCountry();
        string country2;
        if (type == RouteType.Internal)
        {
            country2 = country1;
        }
        else
        {
            do
            {
                country2 = RandomCountry();
            } while (country1 == country2);
        }

        Route route = new()
        {
            DepartureAirport = Countries[country1][Random.Next(Countries[country1].Count)],
            ArrivalAirport = Countries[country2][Random.Next(Countries[country2].Count)],
            RouteType = type,
            TakeOffTime = DateTime.Now.
            AddDays(Random.Next(1, 365)).
            AddMinutes(Random.Next(24 * 60)),
            FlightTime = Random.Next(60, 1000)
        };
        while (route.DepartureAirport == route.ArrivalAirport)
        {
            route.ArrivalAirport = Countries[country2][Random.Next(Countries[country2].Count)];
        }

        return route;
    }

    /// <summary>
    /// Выбирает случайную страну из словаря.
    /// </summary>
    private static string RandomCountry()
    {
        return Countries.Keys.ToArray()[Random.Next(Countries.Count)];
    }
}