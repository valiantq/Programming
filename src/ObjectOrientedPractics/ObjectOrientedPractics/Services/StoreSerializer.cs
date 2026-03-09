namespace ObjectOrientedPractices.Services;

using ObjectOrientedPractices.Model;
using Newtonsoft.Json;
using System.IO;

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
        var directory = Path.GetDirectoryName(_filePath);
        if (directory != null && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using StreamWriter streamWriter = new StreamWriter(_filePath);
        using JsonTextWriter jsonWriter = new JsonTextWriter(streamWriter);

        JsonSerializer serializer = JsonSerializer.Create(_settings);
        serializer.Serialize(jsonWriter, store);
    }

    /// <summary>
    /// Загружает данные магазина из JSON файла.
    /// </summary>
    public static Store? DeserializeStore()
    {
        if (!File.Exists(_filePath))
        {
            return null;
        }

        try
        {
            using StreamReader streamReader = new StreamReader(_filePath);
            using JsonTextReader jsonReader = new JsonTextReader(streamReader);

            JsonSerializer serializer = JsonSerializer.Create(_settings);
            return serializer.Deserialize<Store>(jsonReader);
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
    /// Настройки сериализации JSON.
    /// </summary>
    private static readonly JsonSerializerSettings _settings = new()
    {
        PreserveReferencesHandling = PreserveReferencesHandling.Objects,
        TypeNameHandling = TypeNameHandling.Auto,
        Formatting = Formatting.Indented,
        ObjectCreationHandling = ObjectCreationHandling.Replace,
    };
}
