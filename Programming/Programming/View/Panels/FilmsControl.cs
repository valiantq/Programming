using Programming.Model;

namespace Programming.View.Panels;

public partial class FilmsControl : UserControl
{
    /// <summary>
    /// Массив фильмов для отображения.
    /// </summary>
    private Film[] _films;

    /// <summary>
    /// Выбранный фильм.
    /// </summary>
    private Film _currentFilm;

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

    public FilmsControl()
    {
        InitializeComponent();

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
            FilmDurationTextBox.BackColor = AppColors.ValidationErrorColor;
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
            FilmReleaseYearTextBox.BackColor = AppColors.ValidationErrorColor;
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
            FilmRateTextBox.BackColor = AppColors.ValidationErrorColor;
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
}
