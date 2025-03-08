using System.Text.RegularExpressions;

namespace Programming.Model;

/// <summary>
/// Используется для валидации значений
/// </summary>
public static class Validator
{
    /// <summary>
    /// Проверяет численный параметр на положительность
    /// </summary>
    /// <param name="strictCheck">Будет ли выполнена проверка на равенство нулю</param>
    /// <exception cref="ArgumentException"></exception>
    public static void AssertPositive(string paramName, double value, bool strictCheck = true)
    {
        if (value < 0)
        {
            throw new ArgumentException($"Число не должно быть отрицательным. Параметр {paramName}");
        }
        if (strictCheck && value == 0)
        {
            throw new ArgumentException($"Число не должно быть равным нулю. Параметр {paramName}");
        }
    }

    /// <summary>
    /// Проверяет численный параметр на вхождение в указанный промежуток
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    public static void AssertInRange(string paramName, double value, double min, double max)
    {
        if (min > max)
        {
            throw new ArgumentException("Нижняя граница диапазона была больше верхней");
        }

        if (value > max || value < min)
        {
            throw new ArgumentOutOfRangeException(paramName);
        }
    }

    /// <summary>
    /// Проверяет что значение указанного строкого свойства содержит только английские буквы
    /// </summary>
    /// <exception cref="ArgumentException">sdsd</exception>
    public static void AssertContainsOnlyLetters(string paramName, string value)
    {
        if (!Regex.IsMatch(value, @"^[a-zA-Z]*$"))
        {
            throw new ArgumentException("Строка должна содержать только буквы английского алфавита. " +
                $"Параметр - {paramName}");
        }
    }

    /// <summary>
    /// Проверяет строку, содержащую номер телефона на корректность
    /// </summary>
    /// <exception cref="ArgumentException"></exception>
    public static void AssertPhoneNumber(string paramName, string value)
    {
        Regex phoneNumberRegex = new(@"^\+?\d{1,3}-?(\d{3}|\(\d{3}\))-?\d{3}-?\d{2}-?\d{2}$");
        if (!phoneNumberRegex.IsMatch(value))
        {
            throw new ArgumentException($"Номер телефона был некоректным. Параметр {paramName}");
        }
    }
}
