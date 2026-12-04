using System.Windows;

namespace Lab13App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    //7.2. Отримання та опрацювання даних
    private async void loadButton_Click(object sender, RoutedEventArgs e)
    {
        loadButton.IsEnabled = false;
        statusText.Text = "Завантаження…";

        //7.4. Помилки
        try
        {
            List<CurrencyRate> rates = await CurrencyService.LoadRatesAsync();

            ratesGrid.ItemsSource = rates;

            if (rates.Count == 0)
            {
                statusText.Text = "Нічого не знайдено";
            }
            else
            {
                statusText.Text = $"Дані отримано: {rates.Count} валют, курс на {rates[0].ExchangeDate}";
            }
        }
        catch (Exception)
        {
            statusText.Text = "Не вдалося отримати дані. Перевірте інтернет і спробуйте ще раз.";
        }
        finally
        {
            loadButton.IsEnabled = true;
        }
    }
}
