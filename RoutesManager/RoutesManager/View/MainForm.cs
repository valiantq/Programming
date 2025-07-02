using RoutesManager.Model;
using System.ComponentModel;
using System.Text.Json;

namespace RoutesManager.View;

public partial class MainForm : Form
{
    /// <summary>
    /// Список маршрутов.
    /// </summary>
    private BindingList<Route> Routes { get; set; } = [];

    /// <summary>
    /// Выбранный маршрут.
    /// </summary>
    private Route? _selectedRoute;

    /// <summary>
    /// Возвращает и задает выбранный маршрут.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Route? SelectedRoute
    {
        get => _selectedRoute;
        set
        {
            _selectedRoute = value;
            RouteEditor.RouteCopy = value;
        }
    }

    /// <summary>
    /// Создает экземпляр формы.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();

        RouteEditor.InEditingChanged += InEditingChanged;
        RouteEditor.EditingAcepted += AcceptEdit;
        RouteEditor.EditingCanceled += CancelEdit;
    }

    /// <summary>
    /// Выполняет необходимые действия при загрузке формы.
    /// </summary>
    private void MainForm_Load(object sender, EventArgs e)
    {
        try
        {
            LoadRoutesData();
            MessageBox.Show("Данные маршрутов загружены.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Данные маршрутов не были загружены " +
                    $"или загружены неправильно из-за ошибки:\n{ex.Message}", "Ошибка");
        }
        
        if (Routes.Count > 0)
        {
            RoutesListBox.SelectedIndex = 0;
        }

        RoutesListBox.DataSource = Routes;
        Routes.ListChanged += SortRoutes;
    }

    /// <summary>
    /// Выполняет необходимые действия при закрытии формы.
    /// </summary>
    private void MainForm_Closing(object sender, FormClosingEventArgs e)
    {
        if (MessageBox.Show("Данные маршрутов будут сохранены", "Выйти из приложения?",
            MessageBoxButtons.OKCancel) == DialogResult.OK)
        {
            try
            {
                SaveRoutesData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Данные маршрутов не были сохранены " +
                    $"или сохранены неправильно из-за ошибки\n{ex.Message}");
            }
        }
        else
        {
            e.Cancel = true;
        }
    }

    /// <summary>
    /// Обрабатывает выбор маршрута в списке.
    /// </summary>
    private void RouteSelect(object sender, EventArgs e)
    {
        int i = RoutesListBox.SelectedIndex;
        if (i < 0)
        {
            SelectedRoute = null;
        }
        else
        {
            SelectedRoute = Routes[i];
        }
    }

    /// <summary>
    /// Сортирует маршруты по времени
    /// вылета от ближайших к дальнейшим.
    /// </summary>
    private void SortRoutes(object? sender, ListChangedEventArgs e)
    {
        int n = Routes.Count;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (Routes[j].TakeOffTime < Routes[minIndex].TakeOffTime)
                {
                    minIndex = j;
                }
            }

            if (minIndex != i)
            {
                (Routes[minIndex], Routes[i]) = (Routes[i], Routes[minIndex]);
            }
        }
    }

    /// <summary>
    /// Добавляет случайный маршрут.
    /// </summary>
    private void AddRandomRoute(object sender, EventArgs e)
    {
        Route newRoute = RoutesFactory.RandomRoute();
        Routes.Add(newRoute);
        RoutesListBox.SelectedIndex = Routes.IndexOf(newRoute);
    }

    /// <summary>
    /// Удаляет выбранный маршрут.
    /// </summary>
    private void RemoveSelectedRoute(object sender, EventArgs e)
    {
        int i = RoutesListBox.SelectedIndex;
        if (i == -1) return;

        Routes.RemoveAt(i);

        if (i == Routes.Count)
        {
            i -= 1;
        }

        // Для того, чтобы срабатывало RoutesListBox.SelectedIndexChanged
        RoutesListBox.SelectedIndex = -1;
        RoutesListBox.SelectedIndex = i;

        if (Routes.Count == 0)
        {
            SelectedRoute = null;
        }
    }

    /// <summary>
    /// Очищает список маршрутов.
    /// </summary>
    private void ClearRoutesList(object sender, EventArgs e)
    {
        if (MessageBox.Show("Delete all routes?", "", MessageBoxButtons.OKCancel)
            == DialogResult.OK)
        {
            Routes.Clear();
            SelectedRoute = null;
        }
    }

    /// <summary>
    /// Заменяет выбранный маршрут отредактированным.
    /// </summary>
    private void AcceptEdit(object? sender, EventArgs e)
    {
        ArgumentNullException.ThrowIfNull(SelectedRoute);
        ArgumentNullException.ThrowIfNull(RouteEditor.RouteCopy);

        Route? editedRoute = RouteEditor.RouteCopy;

        Routes[Routes.IndexOf(SelectedRoute)] = editedRoute;
        SelectedRoute = editedRoute;
    }

    /// <summary>
    /// Отменяет результаты редактирования.
    /// </summary>
    private void CancelEdit(object? seneder, EventArgs e)
    {
        SelectedRoute = _selectedRoute;
    }

    /// <summary>
    /// Разрешает или запрещает использование контролов при редактировании.
    /// </summary>
    private void InEditingChanged(object? sender, PropertyChangedEventArgs e)
    {
        foreach (Control c in MainPanel.Controls)
        {
            if (c != SelectedRouteGroupBox)
            {
                c.Enabled = !RouteEditor.InEditing;
            }
        }
    }

    /// <summary>
    /// Считывает список маршрутов из файла в формате json.
    /// </summary>
    private void LoadRoutesData()
    {
        using FileStream fs = new("RoutesData.json", FileMode.Open);
        Routes = JsonSerializer.Deserialize<BindingList<Route>>(fs) ?? [];
    }

    /// <summary>
    /// Сохраняет список маршрутов в файл в формате json.
    /// </summary>
    private void SaveRoutesData()
    {
        using FileStream fs = new("RoutesData.json", FileMode.Create);
        JsonSerializer.Serialize(fs, Routes);
    }
}