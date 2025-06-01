using RoutesManager.Model;
using System.ComponentModel;
using System.Text.Json;

namespace RoutesManager.View;

public partial class MainForm : Form
{
    /// <summary>
    /// Файл с данными маршрутов, с которым в данный момент работает программа.
    /// </summary>
    private FileStream? CurrentFile { get; set; }

    /// <summary>
    /// Список маршрутов.
    /// </summary>
    private List<Route> Routes { get; set; } = [];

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
        //try
        //{
        //    LoadRoutesData();
        //    MessageBox.Show("Данные маршрутов загружены.");
        //}
        //catch (Exception ex)
        //{
        //    DialogResult result = MessageBox.Show(
        //        $"Данные маршрутов не были загружены " +
        //        $"или загружены неправильно из-за ошибки:\n{ex.Message}",
        //        "Ошибка",
        //        MessageBoxButtons.CancelTryContinue);

        //    switch (result)
        //    {
        //        case DialogResult.Continue:
        //            Routes = [];
        //            break;

        //        case DialogResult.TryAgain:

        //            break;

        //        case DialogResult.Cancel:
        //            this.
        //            break;

        //    }
        //}

        //UpdateRoutesList();

        if (Routes.Count > 0)
        {
            RoutesListBox.SelectedIndex = 0;
        }
    }

    /// <summary>
    /// Выполняет необходимые действия при закрытии формы.
    /// </summary>
    private void MainForm_Closing(object sender, FormClosingEventArgs e)
    {
        //DialogResult result = MessageBox.Show(
        //    "Сохранить данные маршрутов?",
        //    "Закрытие приложения",
        //    MessageBoxButtons.YesNoCancel);

        //switch (result)
        //{
        //    case (DialogResult.Yes):

        //}

        //if (true)
        //{
        //    try
        //    {
        //        SaveRoutesData();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Данные маршрутов не были сохранены " +
        //            $"или сохранены неправильно из-за ошибки\n{ex.Message}");
        //    }
        //}
        //else
        //{
        //    e.Cancel = true;
        //}

        CurrentFile?.Close();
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
    /// Обновляет список маршрутов на форме.
    /// </summary>
    private void UpdateRoutesList()
    {
        SortRoutes();

        RoutesListBox.Items.Clear();
        foreach (Route route in Routes)
        {
            RoutesListBox.Items.Add(route);
        }
    }

    /// <summary>
    /// Сортирует маршруты по времени
    /// вылета от ближайших к дальнейшим.
    /// </summary>
    private void SortRoutes()
    {
        Routes.Sort((r1, r2) =>
        (r1.TakeOffTime > r2.TakeOffTime ? 1 : -1));
    }

    /// <summary>
    /// Добавляет случайный маршрут.
    /// </summary>
    private void AddRandomRoute(object sender, EventArgs e)
    {
        Route newRoute = RoutesFactory.RandomRoute();
        Routes.Add(newRoute);
        UpdateRoutesList();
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

        UpdateRoutesList();
        if (i == Routes.Count)
        {
            i -= 1;
        }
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
            Routes = [];
            UpdateRoutesList();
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
        UpdateRoutesList();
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
    /// Открывает выбранный пользователем файл и выводит его содержимое.
    /// </summary>
    private void OpenFile(object sender, EventArgs e)
    {
        CurrentFile?.Close();

        try
        {
            OpenFileDialog dialog = new()
            {
                FileName = "Select a json file",
                Filter = "Файлы json (*.json)|*.json",
                Title = "Open json file"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                CurrentFile = new(dialog.FileName, FileMode.Open);
                Routes = ReadRoutesData(CurrentFile);
                UpdateRoutesList();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось открыть файл из за ошибки:\n{ex.Message}", "Ошибка");
        }
    }

    /// <summary>
    /// Считывает список маршрутов из указанного файла в формате json.
    /// </summary>
    private static List<Route> ReadRoutesData(FileStream file)
    {
        List<Route>? routes = JsonSerializer.Deserialize<List<Route>>(file);
        return routes ?? throw new IOException("Не удалось считать данные.");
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