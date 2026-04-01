using Newtonsoft.Json;
using System.IO;

namespace ContactsEditor.Model.Services;

/// <summary>
/// Предоставляет статические методы для сериализации и десериализации набора объектов класса Contact.
/// </summary>
static class ContactsSerializer
{
    /// <summary>
    /// Путь к файлу с данными магазина.
    /// </summary>
    private static readonly string _filePath =
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\Contacts\\contacts.json";

    /// <summary>
    /// Сохраняет указанную коллекции контактов в JSON файл.
    /// </summary>
    public static void SerializeContacts(IEnumerable<Contact> contacts)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (directory != null && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        
        string jsonString = JsonConvert.SerializeObject(contacts, Formatting.Indented);
        File.WriteAllText(_filePath, jsonString);
    }

    /// <summary>
    /// Считывает список контактов из файла и возвращает его.
    /// В случае неудачи возвращает null.
    /// </summary>
    public static IList<Contact>? DeserializeContacts()
    {
        try
        {
            if (!File.Exists(_filePath)) return null;

            string jsonString = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<Contact>>(jsonString);
        }
        catch
        {
            return null;
        }
    }
}