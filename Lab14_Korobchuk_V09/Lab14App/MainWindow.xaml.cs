using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;

namespace Lab14App;

public partial class MainWindow : Window
{
    private List<CurrencyRate>? _currentRates;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void ShowRates(List<CurrencyRate> rates)
    {
        ratesGrid.ItemsSource = rates;
    }

    private void SetBusy(bool isBusy)
    {
        loadButton.IsEnabled = !isBusy;
        openButton.IsEnabled = !isBusy;
        saveButton.IsEnabled = !isBusy && _currentRates is not null;
        exportCsvButton.IsEnabled = !isBusy && _currentRates is not null;
    }

    //8.5. Обробка мережевих помилок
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

    //8.3. Збереження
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

    //8.4. Відкриття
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

    //10. Завдання для вищої оцінки. Варіант А. Підтримка двох форматів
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
}
