using Rectangle = Programming.Model.Geometry.RectangleColored;

namespace Programming.View.Panels;

public partial class RectanglesControl : UserControl
{
    /// <summary>
    /// Массив прямоугольников для отображения на вкладке ClassesPage.
    /// </summary>
    private Rectangle[] _rectangles;

    /// <summary>
    /// Выбранный на ClassesPage прямоугольник.
    /// </summary>
    private Rectangle _currentRectangle;

    /// <summary>
    /// Возвращает и задает выбранный на ClassesPage прямоугольник .<br/>
    /// При присваивании автоматически выводит его данные в соответствующие TextBox'ы.
    /// </summary>
    private Rectangle CurrentRectangle
    {
        get => _currentRectangle;
        set
        {
            if (value != _currentRectangle)
            {
                _currentRectangle = value;
                ShowRectInfo(value);
            }
        }
    }

    public RectanglesControl()
    {
        InitializeComponent();

        _rectangles = new Rectangle[5];
        Random rand = new();
        for (int i = 0; i < 5; i++)
        {
            Rectangle rect = new()
            {
                Width = rand.Next(5, 50),
                Height = rand.Next(5, 50),
                Color = "AnyColor"
            };
            _rectangles[i] = rect;

            RectsListBox.Items.Add("Rectangle " + (i + 1).ToString());
        }

        CurrentRectangle = _rectangles[0];
        _currentRectangle = _rectangles[0];
    }

    /// <summary>
    /// Обрабатывает смену выбранного прямоугольника.
    /// </summary>
    private void SelectRectangle(object sender, EventArgs e)
    {
        if (RectsListBox.SelectedIndex == -1) return;
        CurrentRectangle = _rectangles[RectsListBox.SelectedIndex];
    }

    /// <summary>
    /// Изменяет длинну выбранного прямоугольника.
    /// </summary>
    private void ChangeCurrentRectLength(object sender, EventArgs e)
    {
        try
        {
            CurrentRectangle.Height = int.Parse(RectHeightTextBox.Text);
            RectHeightTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            RectHeightTextBox.BackColor = AppColors.ValidationErrorColor;
        }
    }

    /// <summary>
    /// Изменяет ширину выбранного прямоугольника.
    /// </summary>
    private void ChangeCurrentRectWidth(object sender, EventArgs e)
    {
        try
        {
            CurrentRectangle.Width = int.Parse(RectWidthTextBox.Text);
            RectWidthTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            RectWidthTextBox.BackColor = AppColors.ValidationErrorColor;
        }
    }

    /// <summary>
    /// Выводит свойства прямоугольника на вкладку ClassesPage
    /// </summary>
    private void ShowRectInfo(Rectangle rect)
    {
        RectIDTextBox.Text = rect.ID.ToString();
        RectHeightTextBox.Text = rect.Height.ToString();
        RectWidthTextBox.Text = rect.Width.ToString();
        RectCenterTextBox.Text = rect.Center.ToString();
        RectColorTextBox.Text = rect.Color;
    }

    /// <summary>
    /// Изменяет цвет выбранного прямоугольника.
    /// </summary>
    private void ChangeCurrentRectColor(object sender, EventArgs e)
    {
        CurrentRectangle.Color = RectColorTextBox.Text;
    }

    /// <summary>
    /// Выполняет поиск прямоугольника с наибольшей шириной.
    /// </summary>
    /// <returns>Его индекс</returns>
    private static int IndexOfMaxWidthRectangle(Rectangle[] rects)
    {
        int maxWidthRectIndex = 0;
        for (int i = 0; i < rects.Length; i++)
        {
            if (rects[i].Width > rects[maxWidthRectIndex].Width)
            {
                maxWidthRectIndex = i;
            }
        }

        return maxWidthRectIndex;
    }

    /// <summary>
    /// Выбирает прямоугольник с максимальной шириной в RectListBox.
    /// </summary>
    private void SelectRectWithMaxWidth(object sender, EventArgs e)
    {
        RectsListBox.SelectedIndex = IndexOfMaxWidthRectangle(_rectangles);
    }
}