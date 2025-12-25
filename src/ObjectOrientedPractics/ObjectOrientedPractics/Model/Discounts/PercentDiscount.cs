using ObjectOrientedPractices.Services;

namespace ObjectOrientedPractices.Model;

/// <summary>
/// Хранит количество процентов скидки, а так же предоставляет методы для получения и расчета скидок.
/// </summary>
public class PercentDiscount : IDiscount, IComparable<PercentDiscount>
{
    private int _percentCount = 0;

    /// <summary>
    /// Возвращает или задает количество процентов скидки.
    /// </summary>
    public int PercentCount
    {
        get => _percentCount;
        private set
        {
            ValueValidator.AssertInRange(nameof(PercentCount), value, 0, 10);
            _percentCount = value;
        }
    }

    /// <summary>
    /// Возвращает или задает категорию товаров, на которые распространяется скидка.
    /// </summary>
    public Category ItemsCategory { get; private set; }

    //private double _spent;

    ///// <summary>
    ///// Возвращает или задает сумму, потраченную на скидочную категорию товаров.
    ///// </summary>
    //public double Spent
    //{
    //    get => _spent;
    //    private set
    //    {
    //        ValueValidator.AssertPositive(nameof(Spent), value);
    //        _spent = value;

    //        int percentCount = (int)Math.Round(_spent / 1000, MidpointRounding.ToPositiveInfinity);
    //        PercentCount = percentCount <= 10 ? percentCount : 10;
    //    }
    //}

    /// <summary>
    /// Возвращает информацию о скидке в виде строки.
    /// </summary>
    public string Info => $"Процентная «{ ItemsCategory }» - { PercentCount }%,";

    /// <summary>
    /// Возвращает размер скидки, который может быть применен к переданному набору товаров.
    /// </summary>
    public double Calculate(List<Item> items)
    {
        double thisCategoryItemsAmount = items
            .Where(item => item.Category == ItemsCategory)
            .Sum(item => item.Cost);

        return thisCategoryItemsAmount * PercentCount / 100;
    }

    /// <summary>
    /// Применяет скидку к переданному набору товаров
    /// и возвращает сумму примененной скидки.
    /// </summary>
    public double Apply(List<Item> items)
    {
        double discount = Calculate(items);

        if (discount > 0) PercentCount = 0;

        return discount;
    }

    /// <summary>
    /// Добавляет баллы за покупку указанного списка товаров.
    /// </summary>
    public void Update(List<Item> items)
    {
        double thisCategoryItemsAmount = items
            .Where(item => item.Category == ItemsCategory)
            .Sum(item => item.Cost);

        PercentCount += (int)thisCategoryItemsAmount / 1000;
    }

    public int CompareTo(PercentDiscount? other)
    {
        ArgumentNullException.ThrowIfNull(other, nameof(other));

        return PercentCount.CompareTo(other.PercentCount);
    }

    /// <summary>
    /// Создает экземпляр скидки с указанным количеством процентов и категорией товаров.
    /// </summary>
    public PercentDiscount(int percentCount, Category itemsCategory)
    {
        PercentCount = percentCount;
        ItemsCategory = itemsCategory;
    }

    /// <summary>
    /// Создает экземпляр процентной скидки на указанную категорию товаров.
    /// </summary>
    public PercentDiscount(Category itemsCategory)
    {
        ItemsCategory = itemsCategory;
    }

    /// <summary>
    /// Создает экземпляр скидки.
    /// </summary>
    public PercentDiscount() { }
}
