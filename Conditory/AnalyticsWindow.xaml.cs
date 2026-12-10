using System;
using System.Windows;

namespace Conditory
{
    public partial class AnalyticsWindow : Window
    {
        public AnalyticsWindow()
        {
            InitializeComponent();
            LoadAnalytics();
        }

        private void LoadAnalytics()
        {
            if (PeriodCombo == null || PeriodCombo.SelectedItem == null) return;

            var selectedItem = PeriodCombo.SelectedItem as System.Windows.Controls.ComboBoxItem;
            if (selectedItem == null) return;

            string period = selectedItem.Content.ToString();

   
            LoadTestData(period);
        }

        private void LoadTestData(string period)
        {
            if (RevenueText == null || OrdersCountText == null || ActiveClientsText == null || AverageCheckText == null || TopProductsText == null)
                return;

            switch (period)
            {
                case "Сегодня":
                    RevenueText.Text = "28 450 ₽";
                    OrdersCountText.Text = "7";
                    ActiveClientsText.Text = "12";
                    AverageCheckText.Text = "4 064 ₽";
                    break;
                case "Неделя":
                    RevenueText.Text = "184 200 ₽";
                    OrdersCountText.Text = "45";
                    ActiveClientsText.Text = "24";
                    AverageCheckText.Text = "4 093 ₽";
                    break;
                case "Месяц":
                    RevenueText.Text = "728 500 ₽";
                    OrdersCountText.Text = "189";
                    ActiveClientsText.Text = "67";
                    AverageCheckText.Text = "3 854 ₽";
                    break;
                case "Год":
                    RevenueText.Text = "8 234 000 ₽";
                    OrdersCountText.Text = "2 156";
                    ActiveClientsText.Text = "342";
                    AverageCheckText.Text = "3 819 ₽";
                    break;
                default:
                    RevenueText.Text = "0 ₽";
                    OrdersCountText.Text = "0";
                    ActiveClientsText.Text = "0";
                    AverageCheckText.Text = "0 ₽";
                    break;
            }

            TopProductsText.Text =
                "1. Торт Дакуаз — 22 400 ₽\n" +
                "2. Торт Шоколадный велюр — 18 900 ₽\n" +
                "3. Пирожное Малиновый кули — 9 800 ₽\n" +
                "4. Миндальный крамбл — 6 500 ₽\n" +
                "5. Конфеты Пралинка — 5 200 ₽";
        }

        private void PeriodCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            LoadAnalytics();
        }

    
        private void MainMenu_Click(object sender, RoutedEventArgs e) { var w = new MainWindow(); w.Show(); this.Close(); }
        private void CatalogMenu_Click(object sender, RoutedEventArgs e) { var w = new CatalogWindow(); w.Show(); this.Close(); }
        private void OrdersMenu_Click(object sender, RoutedEventArgs e) { var w = new OrdersWindow(); w.Show(); this.Close(); }
        private void UsersMenu_Click(object sender, RoutedEventArgs e) { var w = new UsersWindow(); w.Show(); this.Close(); }
        private void StockMenu_Click(object sender, RoutedEventArgs e) { var w = new StockWindow(); w.Show(); this.Close(); }
        private void PrintMenu_Click(object sender, RoutedEventArgs e) { var w = new PrintWindow(); w.Show(); this.Close(); }
        private void SettingsMenu_Click(object sender, RoutedEventArgs e) { var w = new SettingsWindow(); w.Show(); this.Close(); }
        private void ExitMenu_Click(object sender, RoutedEventArgs e) { Application.Current.Shutdown(); }
        private void ProfileIcon_Click(object sender, RoutedEventArgs e) { var w = new ProfileWindow(); w.Show(); this.Close(); }
        private void NotificationIcon_Click(object sender, RoutedEventArgs e) { MessageBox.Show("У вас нет новых уведомлений", "Уведомления", MessageBoxButton.OK, MessageBoxImage.Information); }
        private void SettingsIcon_Click(object sender, RoutedEventArgs e) { var w = new SettingsWindow(); w.Show(); this.Close(); }
    }
}