using Programming.Model;
using Rectangle = Programming.Model.Geometry.RectangleColored;

namespace Programming;

public partial class MainForm : Form
{
    /// <summary>
    /// Список с названиями перечислений из Model
    /// </summary>
    private readonly string[] _myEnums =
    [
        nameof(MyColor),
        nameof(Season),
        nameof(CinemaGenre),
        nameof(PhoneMaker),
        nameof(Weekday),
        nameof(StudyForm)
    ];

    /// <summary>
    /// Массив прямоугольников для отображения
    /// </summary>
    private Rectangle[] _rectangles;

    /// <summary>
    /// Выбранный прямоугольник
    /// </summary>
    private Rectangle _currentRectangle;

    /// <summary>
    /// Выбранный прямоугольник<br/>
    /// При присваивании автоматически выводит его данные в соответствующие TextBox'ы
    /// </summary>
    private Rectangle CurrentRectangle
    {
        get => _currentRectangle;
        set
        {
            if (value != _currentRectangle)
            {
                _currentRectangle = value;
                ClassesRectIDTextBox.Text = value.ID.ToString();
                ClassesRectHeightTextBox.Text = value.Height.ToString();
                ClassesRectWidthTextBox.Text = value.Width.ToString();
                ClassesRectCenterTextBox.Text = value.CenterLocation.ToString();
                ClassesRectColorTextBox.Text = value.Color;
            }
        }
    }

    /// <summary>
    /// Массив фильмов для отображения
    /// </summary>
    private Film[] _films;

    /// <summary>
    /// Выбранный фильм
    /// </summary>
    private Film _currentFilm;

    /// <summary>
    /// Выбранный фильм<br/>
    /// При присваивании автоматически выводит его данные в соответствующие TextBox'ы 
    /// </summary>
    private Film CurrentFilm
    {
        get => _currentFilm;
        set
        {
            if (value != _currentFilm)
            {
                _currentFilm = value;
                FilmTitleTextBox.Text = value.Title;
                FilmDurationTextBox.Text = value.Duration.ToString();
                FilmReleaseYearTextBox.Text = value.ReleaseYear.ToString();
                FilmRateTextBox.Text = value.Rate.ToString();
            }
        }
    }

    /// <summary>
    /// Создает главную форму и запускает приложение
    /// </summary>
    public MainForm()
    {
        InitializeComponent();

        // TODO: For debug
        TabControl.SelectedIndex = 2;

        // Заполняет ListBox'ы перечислениями
        EnumsListBox.Items.AddRange(_myEnums);

        foreach (var value in Enum.GetValues(typeof(Season)))
        {
            SeasonHandleComboBox.Items.Add(value);
        }
        SeasonHandleComboBox.SelectedIndex = 0;

        // Инициализирует массив прямоугольников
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

            ClassesRectsListBox.Items.Add("Rectangle " + (i + 1).ToString());
        }

        CurrentRectangle = _rectangles[0];
        _currentRectangle = _rectangles[0];

        // Инициализирует массив фильмов
        _films = new Film[5];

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

    #region Enums logic

    /// <summary>
    /// Выводит элементы выбранного перечисления в ValuesListBox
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
    /// Выводит число соответствующее выбранному значению из перечисления
    /// </summary>
    private void ShowIntValue(object sender, EventArgs e)
    {
        object? selectedValue = ValuesListBox.SelectedItem;
        if (selectedValue is null) return;

        IntValueTextBox.Text = ((int)selectedValue).ToString();
    }

    /// <summary>
    /// Возвращает тип перечисления выбранного в указанном ListBox
    /// </summary>
    private static Type? GetSelectedEnum(ListBox listBox)
    {
        string selectedTypeName = "Programming.Model." +
            (string?)listBox.SelectedItem;

        return Type.GetType(selectedTypeName);
    }

    /// <summary>
    /// Парсит к дню недели значение, введенное в текстовое поле 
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
    /// в зависимости от выбранного времени года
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
    /// Меняет звет некоторых элементов на указанный
    /// </summary>
    private void ChangeColor(Color color)
    {
        this.BackColor = color;
        EnumsPage.BackColor = color;
    }

    #endregion

    #region Rectangles logic

    /// <summary>
    /// Обрабатывает смену выбранного прямоугольника
    /// </summary>
    private void SelectRectangle(object sender, EventArgs e)
    {
        if (ClassesRectsListBox.SelectedIndex == -1) return;
        CurrentRectangle = _rectangles[((ListBox)sender).SelectedIndex];
    }

    /// <summary>
    /// Изменяет длинну выбранного прямоугольника
    /// </summary>
    private void ChangeCurrentRectLength(object sender, EventArgs e)
    {
        try
        {
            CurrentRectangle.Height = int.Parse(ClassesRectHeightTextBox.Text);
            ClassesRectHeightTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            ClassesRectHeightTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Изменяет ширину выбранного прямоугольника
    /// </summary>
    private void ChangeCurrentRectWidth(object sender, EventArgs e)
    {
        try
        {
            CurrentRectangle.Width = int.Parse(ClassesRectWidthTextBox.Text);
            ClassesRectWidthTextBox.BackColor = Color.White;
        }
        catch (Exception)
        {
            ClassesRectWidthTextBox.BackColor = Color.LightPink;
        }
    }

    /// <summary>
    /// Изменяет цвет выбранного прямоугольника
    /// </summary>
    private void ChangeCurrentRectColor(object sender, EventArgs e)
    {
        CurrentRectangle.Color = ClassesRectColorTextBox.Text;
    }

    /// <summary>
    /// Выполняет поиск прямоугольника с наибольшей шириной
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
    /// Выбирает прямоугольник с максимальной шириной в RectListBox
    /// </summary>
    private void SelectRectWithMaxWidth(object sender, EventArgs e)
    {
        ClassesRectsListBox.SelectedIndex = IndexOfMaxWidthRectangle(_rectangles);
    }

    #endregion

    #region Films logic

    /// <summary>
    /// Обрабатывает выбор фильма в ListBox'е
    /// </summary>
    private void SelectFilm(object sender, EventArgs e)
    {
        if (FilmsListBox.SelectedIndex == -1) return;
        CurrentFilm = _films[((ListBox)sender).SelectedIndex];
    }

    /// <summary>
    /// Изменяет название выбранного фильма
    /// </summary>
    private void ChangeCurrentFilmTitle(object sender, EventArgs e)
    {
        _currentFilm.Title = FilmTitleTextBox.Text;
    }

    /// <summary>
    /// Изменяет длительность выбранного фильма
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
    /// Изменяет год выпуска выбранного фильма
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
    /// Изменяет рейтинг выбранного фильма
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
    /// Выполняет поиск фильма с наивысшим рейтингом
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
    /// Выбирает фильм с максимальным рейтингом
    /// </summary>
    private void FindFilmMaxRate(object sender, EventArgs e)
    {
        FilmsListBox.SelectedIndex = IndexOfFilmWithMaxRate(_films);
    }

    #endregion
}
