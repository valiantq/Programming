using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит количество скидочных баллов, а так же предоставляет методы для получения и расчета скидок.
/// </summary>
public class PointsDiscount : IDiscount, IComparable<PointsDiscount>
{
    private int _points;

    /// <summary>
    /// Возвращает или задает количество скидочных баллов.
    /// </summary>
    public int Points
    {
        get => _points;
        private set
        {
            ValueValidator.AssertPositive(nameof(Points), value, false);
            _points = value;
        }
    }

    /// <summary>
    /// Возвращает информацию о скидке в виде строки.
    /// </summary>
    public string Info => $"Накопительная – {Points} баллов";

    /// <summary>
    /// Возвращает размер скидки, который может быть применен к переданному набору товаров.
    /// </summary>
    public double Calculate(List<Item> items)
    {
        double amount = items.Sum(item => item.Cost);
        if (Points >= amount * 0.3)
        {
            return amount * 0.3;
        }
        return Points;
    }

    /// <summary>
    /// Применяет скидку к переданному набору товаров
    /// и возвращает сумму примененной скидки.
    /// </summary>
    public double Apply(List<Item> items)
    {
        double discount = Calculate(items);
        Points -= (int)Math.Round(discount, MidpointRounding.ToNegativeInfinity);
        return discount;
    }

    /// <summary>
    /// Добавляет баллы за покупку указанного списка товаров.
    /// </summary>
    public void Update(List<Item> items)
    {
        double earnedPoints = items.Sum(item => item.Cost) / 10;
        Points += (int)(Math.Round(earnedPoints, MidpointRounding.ToPositiveInfinity));
    }

    public int CompareTo(PointsDiscount? other)
    {
        ArgumentNullException.ThrowIfNull(other, nameof(other));

        return Points.CompareTo(other.Points);
    }

    /// <summary>
    /// Создает экземпляр скидки с указанным количеством баллов.
    /// </summary>
    public PointsDiscount(int points)
    {
        Points = points;
    }

    /// <summary>
    /// Создает экземпляр скидки.
    /// </summary>
    public PointsDiscount() { }
}
