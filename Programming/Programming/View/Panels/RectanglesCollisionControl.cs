using Programming.Model;
using Programming.Model.Geometry;
using Rectangle = Programming.Model.Geometry.RectangleColored;

namespace Programming.View;

public partial class RectanglesCollisionControl : UserControl
{
    /// <summary>
    /// Список прямугольников для отображения на вкладке RectanglesPage.
    /// </summary>
    private List<Rectangle> _rectangles;

    /// <summary>
    /// Список панелей для отображения прямоугольников
    /// </summary>
    private List<Panel> _rectanglePanels;

    /// <summary>
    /// Выбранный на RectanglesPage прямоугольник.
    /// </summary>
    private Rectangle _currentRectangle;

    /// <summary>
    /// Возвращает и задает выбранный на RectanglesPage прямоугольник.<br/>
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
                ShowRectangleInfo(value);
            }
        }
    }
    public RectanglesCollisionControl()
    {
        InitializeComponent();

        _rectangles = [];
        _rectanglePanels = [];

        for (int i = 0; i < 5; i++)
        {
            AddRandomRectangle(new object(), new EventArgs());
        }

        _currentRectangle = _rectangles[^1];
    }

    /// <summary>
    /// Добавляет случайный прямоугольник.
    /// </summary>
    private void AddRandomRectangle(object sender, EventArgs e)
    {
        Rectangle newRect = RectangleFactory.RandomRect(
            CanvasPanel.Width, CanvasPanel.Height);
        _rectangles.Add(newRect);
        _rectanglePanels.Add(PanelForRectangle(newRect));

        UpdateRectanglesPage();
        RectsListBox.SelectedIndex = _rectangles.Count - 1;
    }

    /// <summary>
    /// Удаляет выбранный прямугольник.
    /// </summary>
    private void RemoveSelectedRectangle(object sender, EventArgs e)
    {
        int selectedIndex = RectsListBox.SelectedIndex;
        if (selectedIndex == -1) return;

        _rectangles.RemoveAt(selectedIndex);
        _rectanglePanels.RemoveAt(selectedIndex);

        UpdateRectanglesPage();
        if (selectedIndex < _rectangles.Count)
        {
            RectsListBox.SelectedIndex = selectedIndex;
        }
        else
        {
            RectsListBox.SelectedIndex = _rectangles.Count - 1;
        }

        if (_rectangles.Count == 0)
        {
            ClearRectangleInfo();
        }
    }

    /// <summary>
    /// Обрабатывает изменение выбранного прямоугольника.
    /// </summary>
    private void SelectRectangle(object sender, EventArgs e)
    {
        int selectedIndex = RectsListBox.SelectedIndex;
        if (selectedIndex == -1)
        {
            ClearRectangleInfo();
        }
        else
        {
            CurrentRectangle = _rectangles[selectedIndex];
        }
    }

    /// <summary>
    /// Обновляет список прямугольников и их отображение.
    /// </summary>
    private void UpdateRectanglesPage()
    {
        RectsListBox.Items.Clear();
        RectsListBox.Items.AddRange(_rectangles.ToArray());

        CanvasPanel.Controls.Clear();
        CanvasPanel.Controls.AddRange(_rectanglePanels.ToArray());

        CheckCollisions();
    }

    /// <summary>
    /// Выводит свойства прямоугольника в соотвующие TextBox'ы.
    /// </summary>
    private void ShowRectangleInfo(Rectangle rect)
    {
        RectIDTextBox.Text = rect.ID.ToString();
        RectXTextBox.Text = rect.Center.X.ToString();
        RectYTextBox.Text = rect.Center.Y.ToString();
        RectWidthTextBox.Text = rect.Width.ToString();
        RectHeightTextBox.Text = rect.Height.ToString();
    }

    /// <summary>
    /// Очищает TextBox'ы со свойствами прямоугольника.
    /// </summary>
    private void ClearRectangleInfo()
    {
        RectIDTextBox.Text = "";
        RectXTextBox.Text = "";
        RectYTextBox.Text = "";
        RectWidthTextBox.Text = "";
        RectHeightTextBox.Text = "";
    }

    /// <summary>
    /// Создает спрайт для прямоугольника.<br/>
    /// *Цвет по умолчанию - зеленый.
    /// </summary>
    public static Panel PanelForRectangle(Rectangle rect)
    {
        return new Panel()
        {
            Location = new Point(
            (int)(rect.Center.X - rect.Width / 2),
            (int)(rect.Center.Y - rect.Height / 2)),
            Width = (int)rect.Width,
            Height = (int)rect.Height,
            BackColor = AppColors.NormalRectColor
        };
    }

    /// <summary>
    /// Подвсвечивает все прямоугольники, которые имеют
    /// хотя бы одно пересечение, красным цветом.
    /// </summary>
    private void CheckCollisions()
    {
        // TODO: Неэффективный метод
        for (int i = 0; i < _rectanglePanels.Count; i++)
        {
            _rectanglePanels[i].BackColor = AppColors.NormalRectColor;
        }

        for (int i = 0; i < _rectangles.Count; i++)
        {
            for (int j = i + 1; j < _rectangles.Count; j++)
            {
                if (CollisionManager.IsCollision(_rectangles[i], _rectangles[j]))
                {
                    _rectanglePanels[i].BackColor = AppColors.CollidingRectColor;
                    _rectanglePanels[j].BackColor = AppColors.CollidingRectColor;
                }
            }
        }
    }

    // <summary>
    /// Обрабатывает изменение свойства выбранного прямоугольника пользователем.
    /// </summary>
    private void ChangeCurrentRectProperty(object sender, EventArgs e)
    {
        TextBox tb = (TextBox)sender;
        try
        {
            double newValue = double.Parse(tb.Text);
            Validator.AssertInRange(nameof(newValue), newValue, 0, int.MaxValue);
            if (tb == RectXTextBox)
            {
                CurrentRectangle.Center = new Point2D(
                    newValue, CurrentRectangle.Center.Y);
            }
            else if (tb == RectYTextBox)
            {
                CurrentRectangle.Center = new Point2D(
                    CurrentRectangle.Center.X, newValue);
            }
            else if (tb == RectWidthTextBox)
            {
                CurrentRectangle.Width = newValue;
            }
            else if (tb == RectHeightTextBox)
            {
                CurrentRectangle.Height = newValue;
            }
            else
            {
                throw new ArgumentException($"{sender} не является подходящим " +
                    "контролом для данного метода");
            }

            // Обновление отображения для измененного прямоугольника
            int currentIndex = _rectangles.IndexOf(CurrentRectangle);
            _rectanglePanels[currentIndex] = PanelForRectangle(CurrentRectangle);

            UpdateRectanglesPage();
            tb.BackColor = Color.White;
        }
        catch (Exception)
        {
            tb.BackColor = AppColors.ValidationErrorColor;
        }
    }
}
