using Programming.Model;
using Programming.Model.Geometry;
using Rectangle = Programming.Model.Geometry.RectangleColored;

namespace Programming;

public partial class MainForm : Form
{
    /// <summary>
    /// Цвет непересекающихся прямоугольников
    /// </summary>
    private static readonly Color _normalRectsColor = Color.FromArgb(127, 127, 255, 127);

    /// <summary>
    /// Цвет непересекающихся прямоугольников
    /// </summary>
    private static readonly Color _collidingRectsColor   = Color.FromArgb(127, 255, 127, 127);

    /// <summary>
    /// Список с названиями перечислений для вывода.
    /// </summary>
    private readonly string[] _enums =
    [
        nameof(MyColor),
        nameof(Season),
        nameof(CinemaGenre),
        nameof(PhoneMaker),
        nameof(Weekday),
        nameof(StudyForm)
    ];

    /// <summary>
    /// Массив прямоугольников для отображения на вкладке ClassesPage.
    /// </summary>
    private Rectangle[] _rectanglesClassesPage;

    /// <summary>
    /// Массив фильмов для отображения.
    /// </summary>
    private Film[] _films;

    /// <summary>
    /// Список прямугольников для отображения на вкладке RectanglesPage.
    /// </summary>
    private List<Rectangle> _rectangles;

    /// <summary>
    /// Список панелей для отображения прямоугольников
    /// </summary>
    private List<Panel> _rectanglePanels;

    /// <summary>
    /// Выбранный на ClassesPage прямоугольник.
    /// </summary>
    private Rectangle _currentRectangleClassesPage;

    /// <summary>
    /// Выбранный фильм.
    /// </summary>
    private Film _currentFilm;

    /// <summary>
    /// Выбранный на RectanglesPage прямоугольник.
    /// </summary>
    private Rectangle _currentRectangle;

    /// <summary>
    /// Возвращает и задает выбранный на ClassesPage прямоугольник .<br/>
    /// При присваивании автоматически выводит его данные в соответствующие TextBox'ы.
    /// </summary>
    private Rectangle CurrentRectangleClassesPage
    {
        get => _currentRectangleClassesPage;
        set
        {
            if (value != _currentRectangleClassesPage)
            {
                _currentRectangleClassesPage = value;
                ShowRectInfoClassesPage(value);
            }
        }
    }
        
    /// <summary>
    /// Возвращает и задает выбранный фильм.<br/>
    /// При присваивании автоматически выводит его данные в соответствующие TextBox'ы.
    /// </summary>
    private Film CurrentFilm
    {
        get => _currentFilm;
        set
        {
            if (value != _currentFilm)
            {
                _currentFilm = value;
                ShowFilmInfo(value);
            }
        }
    }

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

    /// <summary>
    /// Создает главную форму и запускает приложение.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();

        InitializeEnums();
        InitializeRectanglesForClassesPage();
        InitializeFilms();
        InitializeRectangles();

        // TODO: For debug
        TabControl.SelectedIndex = 2;
    }

    #region Enums logic

    /// <summary>
    /// Инициализирует EnumsListBox значениями.
    /// </summary>
    private void InitializeEnums()
    {
        EnumsListBox.Items.AddRange(_enums);

        foreach (var value in Enum.GetValues(typeof(Season)))
        {
            SeasonHandleComboBox.Items.Add(value);
        }
        SeasonHandleComboBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Выводит элементы выбранного перечисления в ValuesListBox.
    /// </summary>
    private void ShowEnumValues(object sender, EventArgs e)
    {
        Type? selectedEnum = GetSelectedEnum(EnumsListBox);
        if (selectedEnum is null) return;

        ValuesListBox.Items.Clear();
        foreach (object value in Enum.GetValues(selectedEnum))
        {
            ValuesListBox.Items.Add(value);
        }
    }

    /// <summary>
    /// Выводит число соответствующее выбранному значению из перечисления.
    /// </summary>
    private void ShowIntValue(object sender, EventArgs e)
    {
        object? selectedValue = ValuesListBox.SelectedItem;
        if (selectedValue is null) return;

        IntValueTextBox.Text = ((int)selectedValue).ToString();
    }

    /// <summary>
    /// Возвращает тип перечисления выбранного в указанном ListBox.
    /// </summary>
    private static Type? GetSelectedEnum(ListBox listBox)
    {
        string selectedTypeName = "Programming.Model." +
            (string?)listBox.SelectedItem;

        return Type.GetType(selectedTypeName);
    }

    /// <summary>
    /// Парсит к дню недели значение, введенное в текстовое поле.
    /// </summary>
    private void ParseWeekday(object sender, EventArgs e)
    {
        string text = WeekdayParsingTextBox.Text;

        if (char.IsDigit(text[0]))
        {
            WeekdayParsingResultLabel.Text = "Нет такого дня недели";
            return;
        }

        if (Enum.TryParse(typeof(Weekday), text, out object? result))
        {
            WeekdayParsingResultLabel.Text = $"Это день недели ({result} = {(int)result})";
        }
        else
        {
            WeekdayParsingResultLabel.Text = "Нет такого дня недели";
        }
    }

    /// <summary>
    /// Выполняет некоторые видимые пользователем действия,<br/>
    /// в зависимости от выбранного времени года.
    /// </summary>
    private void ChangeSeason(object sender, EventArgs e)
    {
        switch (SeasonHandleComboBox.SelectedItem)
        {
            case Season.Spring:
                ChangeColor(Color.LightGreen);
                MessageBox.Show("Скоро лето!", "Настало новое время года");
                break;

            case Season.Summer:
                ChangeColor(Color.Yellow);
                MessageBox.Show("Ура! Солнце!", "Настало новое время года");
                break;

            case Season.Autumn:
                ChangeColor(Color.Orange);
                MessageBox.Show("Опять эта учеба((", "Настало новое время года");
                break;

            case Season.Winter:
                ChangeColor(Color.LightBlue);
                MessageBox.Show("Коньки, лыжи и новый год!", "Настало новое время года");
                break;
        }
    }

    /// <summary>
    /// Меняет цвет некоторых элементов на указанный.
    /// </summary>
    private void ChangeColor(Color color)
    {
        this.BackColor = color;
        EnumsPage.BackColor = color;
    }

    #endregion

    #region Rectangles logic (Classes Page)

    /// <summary>
    /// Инициализирует прямоугольники для ClassesPage.
    /// </summary>
    private void InitializeRectanglesForClassesPage()
    {
        _rectanglesClassesPage = new Rectangle[5];

        Random rand = new();
        for (int i = 0; i < 5; i++)
        {
            Rectangle rect = new()
            {
                Width = rand.Next(5, 50),
                Height = rand.Next(5, 50),
                Color = "AnyColor"
            };
            _rectanglesClassesPage[i] = rect;

            ClassesRectsListBox.Items.Add("Rectangle " + (i + 1).ToString());
        }

        CurrentRectangleClassesPage = _rectanglesClassesPage[0];
        _currentRectangleClassesPage = _rectanglesClassesPage[0];
    }

    /// <summary>
    /// Обрабатывает смену выбранного прямоугольника.
    /// </summary>
    private void SelectRectangleClassesPage(object sender, EventArgs e)
    {
        if (ClassesRectsListBox.SelectedIndex == -1) return;
        CurrentRectangleClassesPage = _rectanglesClassesPage[((ListBox)sender).SelectedIndex];
    }

    /// <summary>
    /// Изменяет длинну выбранного прямоугольника.
    /// </summary>
    private void ChangeCurrentRectLengthClassesPage(object sender, EventArgs e)
    {
        try
        {
            CurrentRectangleClassesPage.Height = int.Parse(ClassesRectHeightTextBox.Text);
            ClassesRectHeightTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            ClassesRectHeightTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Изменяет ширину выбранного прямоугольника.
    /// </summary>
    private void ChangeCurrentRectWidthClassesPage(object sender, EventArgs e)
    {
        try
        {
            CurrentRectangleClassesPage.Width = int.Parse(ClassesRectWidthTextBox.Text);
            ClassesRectWidthTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            ClassesRectWidthTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Выводит свойства прямоугольника на вкладку ClassesPage
    /// </summary>
    private void ShowRectInfoClassesPage(Rectangle rect)
    {
        ClassesRectIDTextBox.Text = rect.ID.ToString();
        ClassesRectHeightTextBox.Text = rect.Height.ToString();
        ClassesRectWidthTextBox.Text = rect.Width.ToString();
        ClassesRectCenterTextBox.Text = rect.Center.ToString();
        ClassesRectColorTextBox.Text = rect.Color;
    }

    /// <summary>
    /// Изменяет цвет выбранного прямоугольника.
    /// </summary>
    private void ChangeCurrentRectColorClassesPage(object sender, EventArgs e)
    {
        CurrentRectangleClassesPage.Color = ClassesRectColorTextBox.Text;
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
        ClassesRectsListBox.SelectedIndex = IndexOfMaxWidthRectangle(_rectanglesClassesPage);
    }

    #endregion

    #region Films logic

    /// <summary>
    /// Инициализирует фильмы.
    /// </summary>
    private void InitializeFilms()
    {
        _films = new Film[5];

        Random rand = new();
        for (int i = 0; i < 5; i++)
        {
            Film film = new()
            {
                Title = "AnyTitle",
                Duration = rand.Next(3600, 14400),
                ReleaseYear = rand.Next(1800, DateTime.Now.Year),
                Rate = rand.Next(0, 10) + rand.Next(0, 10) / 10.0,
            };
            _films[i] = film;

            FilmsListBox.Items.Add("Film " + (i + 1).ToString());
        }

        CurrentFilm = _films[0];
        _currentFilm = _films[0];
    }

    /// <summary>
    /// Обрабатывает выбор фильма в ListBox'е.
    /// </summary>
    private void SelectFilm(object sender, EventArgs e)
    {
        if (FilmsListBox.SelectedIndex == -1) return;
        CurrentFilm = _films[((ListBox)sender).SelectedIndex];
    }

    /// <summary>
    /// Изменяет название выбранного фильма.
    /// </summary>
    private void ChangeCurrentFilmTitle(object sender, EventArgs e)
    {
        _currentFilm.Title = FilmTitleTextBox.Text;
    }

    /// <summary>
    /// Изменяет длительность выбранного фильма.
    /// </summary>
    private void ChangeCurrentFilmDuration(object sender, EventArgs e)
    {
        try
        {
            _currentFilm.Duration = int.Parse(FilmDurationTextBox.Text);
            FilmDurationTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            FilmDurationTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Изменяет год выпуска выбранного фильма.
    /// </summary>
    private void ChangeCurrentFilmReleaseYear(object sender, EventArgs e)
    {
        try
        {
            _currentFilm.ReleaseYear = int.Parse(FilmReleaseYearTextBox.Text);
            FilmReleaseYearTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            FilmReleaseYearTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Изменяет рейтинг выбранного фильма.
    /// </summary>
    private void ChangeCurrentFilmRate(object sender, EventArgs e)
    {
        try
        {
            _currentFilm.Rate = double.Parse(FilmRateTextBox.Text);
            FilmRateTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            FilmRateTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Выводит информацию о фильме на ClassesPage.
    /// </summary>
    private void ShowFilmInfo(Film film)
    {
        FilmTitleTextBox.Text = film.Title;
        FilmDurationTextBox.Text = film.Duration.ToString();
        FilmReleaseYearTextBox.Text = film.ReleaseYear.ToString();
        FilmRateTextBox.Text = film.Rate.ToString();
    }

    /// <summary>
    /// Выполняет поиск фильма с наивысшим рейтингом.
    /// </summary>
    private static int IndexOfFilmWithMaxRate(Film[] films)
    {
        int index = 0;
        for (int i = 1; i < films.Length; i++)
        {
            if (films[i].Rate > films[index].Rate)
            {
                index = i;
            }
        }

        return index;
    }

    /// <summary>
    /// Выбирает фильм с максимальным рейтингом.
    /// </summary>
    private void FindFilmMaxRate(object sender, EventArgs e)
    {
        FilmsListBox.SelectedIndex = IndexOfFilmWithMaxRate(_films);
    }

    #endregion

    #region Rectangles logic (Rectangles Page)

    /// <summary>
    /// Инциализирует список прямоугольников 5-ю случайными экземплярами.
    /// </summary> 
    private void InitializeRectangles()
    {
        _rectangles = [];
        _rectanglePanels = [];

        for (int i = 0; i < 5; i++)
        {
            AddRandomRectangle(new object(), new EventArgs());
        }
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
        if (selectedIndex != _rectangles.Count)
        {
            RectsListBox.SelectedIndex = selectedIndex;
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
        RectIDTextBox.Text     = rect.ID.ToString();
        RectXTextBox.Text      = rect.Center.X.ToString();
        RectYTextBox.Text      = rect.Center.Y.ToString();
        RectWidthTextBox.Text  = rect.Width.ToString();
        RectHeightTextBox.Text = rect.Height.ToString();
    }

    /// <summary>
    /// Очищает TextBox'ы со свойствами прямоугольника.
    /// </summary>
    private void ClearRectangleInfo()
    {
        RectIDTextBox.Text     = "";
        RectXTextBox.Text      = "";
        RectYTextBox.Text      = "";
        RectWidthTextBox.Text  = "";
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
            BackColor = _normalRectsColor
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
            _rectanglePanels[i].BackColor = _normalRectsColor;
        }

        for (int i = 0; i < _rectangles.Count; i++)
        {
            for (int j = i + 1; j < _rectangles.Count; j++)
            {
                if (CollisionManager.IsCollision(_rectangles[i], _rectangles[j]))
                {
                    _rectanglePanels[i].BackColor = _collidingRectsColor;
                    _rectanglePanels[j].BackColor = _collidingRectsColor;
                }
            }
        }
    }
    
    // <summary>
    /// Обрабатывает изменение свойства выбранного прямоугольника пользователем.
    /// </summary>
    private void ChangeCurrentRectProperty(object sender, EventArgs e)
    {
        // TODO: Плохой метод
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
            tb.BackColor = Color.LightPink;
        }
    }

    #endregion
}
