using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace Lab15App;

public partial class MainWindow : Window
{
    private List<CurrencyRate>? _currentRates;

    private readonly RatesDatabaseService _databaseService;
    private readonly string _databasePath;
    private int? _selectedSavedId;

    public MainWindow()
    {
        InitializeComponent();

        _databasePath = AppPaths.GetDatabasePath();
        _databaseService = new RatesDatabaseService(_databasePath);
    }

    private void ShowRates(List<CurrencyRate> rates)
    {
        ratesGrid.ItemsSource = rates;
    }

    private void SetBusy(bool isBusy)
    {
        bool hasCurrentRates = _currentRates is not null;
        bool hasSelectedRate = ratesGrid.SelectedItem is CurrencyRate;
        bool hasSelectedSavedItem = _selectedSavedId is not null;

        loadButton.IsEnabled = !isBusy;
        openButton.IsEnabled = !isBusy;
        saveButton.IsEnabled = !isBusy && hasCurrentRates;
        exportCsvButton.IsEnabled = !isBusy && hasCurrentRates;

        saveToDatabaseButton.IsEnabled = !isBusy && hasSelectedRate;
        refreshDatabaseButton.IsEnabled = !isBusy;
        ratesGrid.IsEnabled = !isBusy;
        savedGrid.IsEnabled = !isBusy;

        notesTextBox.IsEnabled = !isBusy && hasSelectedSavedItem;
        favoriteCheckBox.IsEnabled = !isBusy && hasSelectedSavedItem;
        updateButton.IsEnabled = !isBusy && hasSelectedSavedItem;
        deleteButton.IsEnabled = !isBusy && hasSelectedSavedItem;
    }

    private async void loadButton_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true);
        statusText.Text = "Завантаження з інтернету…";

        try
        {
            List<CurrencyRate> rates = await CurrencyService.LoadRatesAsync();

            if (rates.Count == 0)
            {
                statusText.Text = "Нічого не знайдено";
                return;
            }

            _currentRates = rates;
            ShowRates(rates);

            sourceText.Text = $"Джерело: {CurrencyService.SourceName}, отримано з інтернету о {DateTime.Now:HH:mm}";
            statusText.Text = $"Дані отримано: {rates.Count} валют, курс на {rates[0].ExchangeDate}";
        }
        catch (HttpRequestException)
        {
            statusText.Text = "Не вдалося з’єднатися із сервером.";
        }
        catch (TaskCanceledException)
        {
            statusText.Text = "Сервер не відповів за відведений час.";
        }
        catch (JsonException)
        {
            statusText.Text = "Сервер повернув дані неочікуваного формату.";
        }
        catch (KeyNotFoundException)
        {
            statusText.Text = "Сервер повернув дані неочікуваного формату.";
        }
        catch (InvalidOperationException)
        {
            statusText.Text = "Сервер повернув дані неочікуваного формату.";
        }
        catch (Exception ex)
        {
            statusText.Text = "Сталася непередбачена помилка.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void saveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentRates is null)
        {
            statusText.Text = "Спочатку завантажте або відкрийте дані.";
            return;
        }

        SaveFileDialog dialog = new SaveFileDialog
        {
            Title = "Зберегти курси валют",
            Filter = "JSON files (*.json)|*.json",
            DefaultExt = "json",
            AddExtension = true,
            FileName = $"rates-{DateTime.Now:yyyy-MM-dd}.json"
        };

        if (dialog.ShowDialog() != true)
        {
            statusText.Text = "Збереження скасовано.";
            return;
        }

        SetBusy(true);
        statusText.Text = "Збереження файла…";

        try
        {
            RatesSnapshot snapshot = new RatesSnapshot
            {
                DataSource = CurrencyService.SourceName,
                SourceUrl = CurrencyService.SourceUrl,
                SavedAt = DateTimeOffset.Now,
                Items = _currentRates
            };

            await JsonFileService.SaveAsync(dialog.FileName, snapshot);

            statusText.Text = $"Файл збережено: {Path.GetFileName(dialog.FileName)}";
        }
        catch (UnauthorizedAccessException)
        {
            statusText.Text = "Немає дозволу на запис у вибране місце.";
        }
        catch (IOException)
        {
            statusText.Text = "Не вдалося записати файл. Можливо, він уже відкритий.";
        }
        catch (Exception ex)
        {
            statusText.Text = "Не вдалося зберегти файл.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void openButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Відкрити курси валют",
            Filter = "JSON files (*.json)|*.json",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog() != true)
        {
            statusText.Text = "Відкриття скасовано.";
            return;
        }

        SetBusy(true);
        statusText.Text = "Читання файла…";

        try
        {
            RatesSnapshot snapshot = await JsonFileService.LoadAsync<RatesSnapshot>(dialog.FileName);

            if (snapshot.Items.Count == 0)
            {
                statusText.Text = "Файл прочитано, але він не містить записів.";
                return;
            }

            foreach (CurrencyRate rate in snapshot.Items)
            {
                if (rate.Code == "")
                {
                    throw new JsonException("У файлі є курс валюти без коду.");
                }
            }

            _currentRates = snapshot.Items;
            ShowRates(snapshot.Items);

            string fileName = Path.GetFileName(dialog.FileName);
            string savedTime = snapshot.SavedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

            sourceText.Text = $"Джерело: локальний файл {fileName}, збережено {savedTime}";
            statusText.Text = $"Відкрито {snapshot.Items.Count} валют з файла.";
        }
        catch (JsonException)
        {
            statusText.Text = "Файл не є коректним файлом даних цього застосунку.";
        }
        catch (UnauthorizedAccessException)
        {
            statusText.Text = "Немає дозволу на читання вибраного файла.";
        }
        catch (IOException)
        {
            statusText.Text = "Не вдалося прочитати файл.";
        }
        catch (Exception ex)
        {
            statusText.Text = "Не вдалося відкрити файл.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void exportCsvButton_Click(object sender, RoutedEventArgs e)
    {
        if (_currentRates is null)
        {
            statusText.Text = "Спочатку завантажте або відкрийте дані.";
            return;
        }

        SaveFileDialog dialog = new SaveFileDialog
        {
            Title = "Експорт курсів у CSV",
            Filter = "CSV files (*.csv)|*.csv",
            DefaultExt = "csv",
            AddExtension = true,
            FileName = $"rates-{DateTime.Now:yyyy-MM-dd}.csv"
        };

        if (dialog.ShowDialog() != true)
        {
            statusText.Text = "Експорт скасовано.";
            return;
        }

        SetBusy(true);
        statusText.Text = "Експорт у CSV…";

        try
        {
            await CsvFileService.ExportAsync(dialog.FileName, _currentRates);

            statusText.Text = $"CSV збережено: {Path.GetFileName(dialog.FileName)}";
        }
        catch (UnauthorizedAccessException)
        {
            statusText.Text = "Немає дозволу на запис у вибране місце.";
        }
        catch (IOException)
        {
            statusText.Text = "Не вдалося записати файл. Можливо, він уже відкритий.";
        }
        catch (Exception ex)
        {
            statusText.Text = "Не вдалося експортувати файл.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    //8. Ініціалізація бази даних
    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        statusText.Text = "Підготовка бази даних…";

        try
        {
            await _databaseService.InitializeAsync();
            await RefreshSavedItemsAsync();

            SetBusy(false);
            statusText.Text = $"База даних готова: {_databasePath}";
        }
        catch (SqliteException ex)
        {
            statusText.Text = "Не вдалося створити або відкрити базу даних.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (Exception ex)
        {
            statusText.Text = "Сталася помилка під час підготовки бази даних.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private void ClearSavedSelection()
    {
        _selectedSavedId = null;
        notesTextBox.Clear();
        favoriteCheckBox.IsChecked = false;

        notesTextBox.IsEnabled = false;
        favoriteCheckBox.IsEnabled = false;
        updateButton.IsEnabled = false;
        deleteButton.IsEnabled = false;
    }

    //11.3. Read
    private async Task RefreshSavedItemsAsync()
    {
        List<SavedExchangeRate> items = await _databaseService.GetAllAsync();

        savedGrid.ItemsSource = items;
        savedGrid.SelectedItem = null;
        ClearSavedSelection();

        savedCountText.Text = $"Записів у базі: {items.Count}";
        statusText.Text = $"Збережених записів: {items.Count}.";
    }

    private async void refreshDatabaseButton_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true);
        statusText.Text = "Оновлення списку…";

        try
        {
            await RefreshSavedItemsAsync();
        }
        catch (SqliteException ex)
        {
            statusText.Text = "Не вдалося прочитати базу даних.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (Exception ex)
        {
            statusText.Text = "Сталася помилка під час оновлення списку.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ratesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        saveToDatabaseButton.IsEnabled = ratesGrid.SelectedItem is CurrencyRate;
    }

    //11.2. Create
    private async void saveToDatabaseButton_Click(object sender, RoutedEventArgs e)
    {
        if (ratesGrid.SelectedItem is not CurrencyRate rate)
        {
            statusText.Text = "Оберіть валюту у верхній таблиці.";
            return;
        }

        SetBusy(true);
        statusText.Text = "Збереження в базі даних…";

        try
        {
            //13. Завдання для вищої оцінки. Варіант Б. Захист від дублікатів
            if (await _databaseService.ExistsAsync(rate.Code, rate.ExchangeDate))
            {
                statusText.Text = $"Курс {rate.Code} на {rate.ExchangeDate} уже є в базі.";
                return;
            }

            SavedExchangeRate entity = new SavedExchangeRate
            {
                Code = rate.Code,
                Name = rate.Name,
                Rate = rate.Rate,
                ExchangeDate = rate.ExchangeDate,
                SourceUrl = CurrencyService.SourceUrl,
                SavedAtUtc = DateTime.UtcNow,
                Notes = "",
                IsFavorite = false
            };

            int newId = await _databaseService.AddAsync(entity);
            await RefreshSavedItemsAsync();

            statusText.Text = $"Запис збережено в базі. Id = {newId}.";
        }
        catch (DbUpdateException ex)
        {
            statusText.Text = "Не вдалося зберегти запис у базі даних.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (SqliteException ex)
        {
            statusText.Text = "Помилка бази даних під час збереження.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (Exception ex)
        {
            statusText.Text = "Сталася помилка під час збереження.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void savedGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (savedGrid.SelectedItem is not SavedExchangeRate item)
        {
            ClearSavedSelection();
            return;
        }

        _selectedSavedId = item.Id;
        notesTextBox.Text = item.Notes;
        favoriteCheckBox.IsChecked = item.IsFavorite;

        notesTextBox.IsEnabled = true;
        favoriteCheckBox.IsEnabled = true;
        updateButton.IsEnabled = true;
        deleteButton.IsEnabled = true;

        statusText.Text = $"Вибрано запис Id = {item.Id}, валюта: {item.Code}.";
    }

    //11.4. Update
    private async void updateButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedSavedId is null)
        {
            statusText.Text = "Оберіть запис у таблиці збережених.";
            return;
        }

        string notes = notesTextBox.Text.Trim();

        if (notes.Length > 500)
        {
            statusText.Text = "Примітка не може перевищувати 500 символів.";
            return;
        }

        int id = _selectedSavedId.Value;
        bool isFavorite = favoriteCheckBox.IsChecked == true;

        SetBusy(true);
        statusText.Text = "Збереження змін…";

        try
        {
            bool updated = await _databaseService.UpdateAsync(id, notes, isFavorite);

            if (!updated)
            {
                await RefreshSavedItemsAsync();
                statusText.Text = "Запис уже не існує.";
                return;
            }

            await RefreshSavedItemsAsync();
            statusText.Text = $"Запис Id = {id} оновлено.";
        }
        catch (DbUpdateException ex)
        {
            statusText.Text = "Не вдалося оновити запис.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (SqliteException ex)
        {
            statusText.Text = "Помилка бази даних під час оновлення.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (Exception ex)
        {
            statusText.Text = "Сталася помилка під час оновлення запису.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    //11.5. Delete
    private async void deleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedSavedId is null)
        {
            statusText.Text = "Оберіть запис у таблиці збережених.";
            return;
        }

        int id = _selectedSavedId.Value;

        MessageBoxResult answer = MessageBox.Show(
            $"Видалити запис Id = {id}?",
            "Підтвердження видалення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (answer != MessageBoxResult.Yes)
        {
            statusText.Text = "Видалення скасовано.";
            return;
        }

        SetBusy(true);
        statusText.Text = "Видалення…";

        try
        {
            bool deleted = await _databaseService.DeleteAsync(id);

            await RefreshSavedItemsAsync();

            if (!deleted)
            {
                statusText.Text = "Запис уже не існує.";
                return;
            }

            statusText.Text = $"Запис Id = {id} видалено.";
        }
        catch (DbUpdateException ex)
        {
            statusText.Text = "Не вдалося видалити запис.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (SqliteException ex)
        {
            statusText.Text = "Помилка бази даних під час видалення.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        catch (Exception ex)
        {
            statusText.Text = "Сталася помилка під час видалення.";
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }
}
