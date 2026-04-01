using Newtonsoft.Json;
using System.IO;

namespace View.Model.Services;

/// <summary>
/// Предоставляет статические методы для сериализации и десериализации объектов класса Contact.
/// </summary>
internal static class ContactSerializer
{
    /// <summary>
    /// Сохраняет данные указанного контакта в файл.
    /// </summary>
    public static void SerializeContact(Contact contact)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (directory != null && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string jsonString = JsonConvert.SerializeObject(contact, Formatting.Indented);
        File.WriteAllText(_filePath, jsonString);
    }

    /// <summary>
    /// Считывает данные контакта из файла и возвращает его в виде объекта <see cref="Contact"/>.
    /// В случае неудачи возвращает null.
    /// </summary>
    public static Contact? DeserializeContact()
    {
        if (!File.Exists(_filePath)) return null;

        string jsonString = File.ReadAllText(_filePath);
        return JsonConvert.DeserializeObject<Contact>(jsonString);
    }

    /// <summary>
    /// Путь к файлу с данными магазина относительно корневой папки приложения.
    /// </summary>
    private static readonly string _filePath =
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "\\Contacts\\contact.json";
}
