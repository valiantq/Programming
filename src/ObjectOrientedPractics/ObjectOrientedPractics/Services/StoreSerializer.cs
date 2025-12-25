namespace ObjectOrientedPractices.Services;

using ObjectOrientedPractices.Model;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

/// <summary>
/// Предоставляет статические методы для сохранения и загрузки данных магазина.
/// </summary>
public static class StoreSerializer
{
    /// <summary>
    /// Сохраняет данные магазина в JSON файл.
    /// </summary>
    public static void SerializeStore(Store store)
    {
        using var fs = new FileStream(_filePath, FileMode.Create);
        JsonSerializer.Serialize(fs, store, _options);
    }

    /// <summary>
    /// Загружает данные магазина из JSON файла.
    /// </summary>
    public static Store? DeserializeStore()
    {
        try
        {
            using var fs = new FileStream(_filePath, FileMode.OpenOrCreate);
            return JsonSerializer.Deserialize<Store>(fs, _options);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Путь к файлу с данными магазина относительно корневой папки приложения.
    /// </summary>
    private const string _filePath = "data\\store.json";

    /// <summary>
    /// Опции сериализации JSON.
    /// </summary>
    private static readonly JsonSerializerOptions _options = new()
    {
        ReferenceHandler = ReferenceHandler.Preserve,
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { ConfigurePolymorphism }
        }
    };

    /// <summary>
    /// Добавляет в тип информацию для поддержки полиморфной сериализации/десериализации.
    /// </summary>
    private static void ConfigurePolymorphism(JsonTypeInfo typeInfo)
    {
        List<JsonDerivedType> iDiscountTypes =
        [
            new JsonDerivedType(typeof(PointsDiscount), "pointsDiscount"),
            new JsonDerivedType(typeof(PercentDiscount), "percentDiscount")
        ];
        List<JsonDerivedType> baseOrderTypes =
        [
            new JsonDerivedType(typeof(Order), "Order"),
            new JsonDerivedType(typeof(PriorityOrder), "PriorityOrder"),
        ];

        if (typeInfo.Type == typeof(Order) || typeInfo.Type == typeof(IDiscount))
        {
            typeInfo.PolymorphismOptions = new JsonPolymorphismOptions
            {
                TypeDiscriminatorPropertyName = "$type",
                IgnoreUnrecognizedTypeDiscriminators = true,
                UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization,
            };

            if (typeInfo.Type == typeof(Order))
            {
                foreach (var type in baseOrderTypes)
                {
                    typeInfo.PolymorphismOptions.DerivedTypes.Add(type);
                }
            }
            if (typeInfo.Type == typeof(IDiscount))
            {
                foreach (var type in iDiscountTypes)
                {
                    typeInfo.PolymorphismOptions.DerivedTypes.Add(type);
                }
            }
        }
    }
}
