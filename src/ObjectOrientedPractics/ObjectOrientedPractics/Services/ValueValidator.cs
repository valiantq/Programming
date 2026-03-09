using System.Text.RegularExpressions;

namespace ObjectOrientedPractices.Services;

/// <summary>
/// Предоставляет статические методы для валидации параметров.
/// </summary>
public static class ValueValidator
{
    /// <summary>
    /// Проверяет численный параметр на положительность.
    /// </summary>
    /// <param name="paramName">Имя проверяемого параметра.</param>
    /// <param name="value">Проверяемая величина.</param>
    /// <param name="strictCheck">Будет ли выполнена проверка на равенство нулю.</param>
    /// <exception cref="ArgumentException"></exception>
    public static void AssertPositive(string paramName, double value, bool strictCheck = true)
    {
        if (value < 0)
        {
            throw new ArgumentException("Число не должно быть отрицательным", paramName);
        }
        if (strictCheck && value == 0)
        {
            throw new ArgumentException("Число не должно быть равным нулю", paramName);
        }
    }

    /// <summary>
    /// Проверяет численный параметр на нестрогое вхождение в указанный промежуток.
    /// </summary>
    /// <param name="paramName">Имя проверяемого параметра.</param>
    /// <param name="value">Проверяемая величина.</param>
    /// <param name="min">Нижняя граница диапазона</param>
    /// <param name="max">Верхняя граница диапазона</param>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static void AssertInRange(string paramName, double value, double min, double max)
    {
        if (min > max)
        {
            throw new ArgumentException("Нижняя граница диапазона была больше верхней");
        }

        if (value > max || value < min)
        {
            throw new ArgumentOutOfRangeException($"Число должно входить в промежуток [{min}, {max}]", paramName);
        }
    }

    /// <summary>
    /// Проверяет что значение указанного строкового свойства содержит только английские буквы.
    /// </summary>
    /// <param name="paramName">Имя проверяемого параметра.</param>
    /// <param name="value">Проверяемая величина.</param>
    /// <exception cref="ArgumentException"></exception>
    public static void AssertContainsOnlyLetters(string paramName, string value)
    {
        if (!Regex.IsMatch(value, @"^[a-zA-Z]*$"))
        {
            throw new ArgumentException("Строка должна содержать только буквы английского алфавита", paramName);
        }
    }

    /// <summary>
    /// Проверяет что значение указанного строкового свойства содержит только цифры.
    /// </summary>
    /// <param name="paramName">Имя проверяемого параметра.</param>
    /// <param name="value">Проверяемая величина.</param>
    /// <exception cref="ArgumentException"></exception>
    public static void AssertContainsOnlyDigits(string paramName, string value)
    {
        if (!Regex.IsMatch(value, @"^\d*$"))
        {
            throw new ArgumentException("Строка должна содержать только цифры", paramName);
        }
    }

    /// <summary>
    /// Проверяет строку, содержащую номер телефона на корректность.
    /// </summary>
    /// <param name="paramName">Имя проверяемого параметра.</param>
    /// <param name="value">Проверяемая величина.</param>
    /// <exception cref="ArgumentException"></exception>
    public static void AssertPhoneNumber(string paramName, string value)
    {
        Regex phoneNumberRegex = new(@"^\+?\d{1,3}-?(\d{3}|\(\d{3}\))-?\d{3}-?\d{2}-?\d{2}$");
        if (!phoneNumberRegex.IsMatch(value))
        {
            throw new ArgumentException("Номер телефона был некорректным", paramName);
        }
    }

    /// <summary>
    /// Проверяет строку на её длину.
    /// </summary>
    /// <param name="value">Строка для проверки.</param>
    /// <param name="maxLength">Максимальная длина строки.</param>
    /// <param name="propertyName">Имя проверяемого свойства.</param>
    public static void AssertStringOnLength(string value, int maxLength, string propertyName)
    {
        AssertInRange(propertyName, value.Length, 0, maxLength);
    }

    /// <summary>
    /// Проверяет, что указанная дата находится в будущем, относительно текущей во время вызова.
    /// </summary>
    /// <param name="paramName">Имя проверяемого параметра.</param>
    /// <param name="value">Проверяемая величина.</param>
    /// <exception cref="ArgumentException"></exception>
    public static void AssertDateTimeInFuture(string paramName, DateTime value)
    {
        if (value <= DateTime.Now)
        {
            throw new ArgumentException("Дата была раньше чем текущая.", paramName);
        }
    }

    public static void AssertEnumerableContainsValue<T>(string paramName, T value, IEnumerable<T> validValues)
    {
        if (!validValues.Contains(value))
        {
            throw new ArgumentException("Коллекция не содержала указанного элемента", paramName);
        }
    }
}
   