namespace ObjectOrientedPractices.Services;

using ObjectOrientedPractices.Model;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Предоставляет статические методы для сохранения и загрузки данных магазина.
/// </summary>
public static class StoreSerializer
{
    /// <summary>
    /// Путь к файлу с данными магазина относительно корневой папки приложения.
    /// </summary>
    private const string _filePath = "data\\store.json";

    /// <summary>
    /// Опции сериализации JSON.
    /// </summary>
    private static readonly JsonSerializerOptions _options = new()
    {
        ReferenceHandler = ReferenceHandler.Preserve
    };

    /// <summary>
    /// Сохраняет данные магазина в JSON файл.
    /// </summary>
    public static void SerializeStore(Store store)
    {
        using var fs = new FileStream(_filePath, FileMode.OpenOrCreate);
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
}
