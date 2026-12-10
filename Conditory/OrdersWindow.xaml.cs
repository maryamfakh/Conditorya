using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class OrdersWindow : Window
    {
        public ObservableCollection<Order> OrdersList { get; set; }
        private List<Order> AllOrdersList { get; set; }

        public OrdersWindow()
        {
            InitializeComponent();
            OrdersList = new ObservableCollection<Order>();
            AllOrdersList = new List<Order>();
            LoadOrders();

            if (OrdersDataGrid != null)
            {
                OrdersDataGrid.ItemsSource = OrdersList;
            }

            if (SearchOrderBox != null)
                SearchOrderBox.TextChanged += SearchOrderBox_TextChanged;

            if (StatusFilterCombo != null)
                StatusFilterCombo.SelectionChanged += StatusFilterCombo_SelectionChanged;

            if (DateFilterPicker != null)
                DateFilterPicker.SelectedDateChanged += DateFilterPicker_SelectedDateChanged;
        }

        private void LoadOrders()
        {
            AllOrdersList.Clear();
            OrdersList.Clear();

            string query = @"SELECT o.id_order, 
                            FORMAT(o.order_date, 'dd.MM.yyyy') as OrderDate,
                            u.username as ClientName,
                            o.total_amount,
                            CASE o.status 
                                WHEN 0 THEN 'Новый' 
                                WHEN 1 THEN 'Готов' 
                                WHEN 2 THEN 'Выдан' 
                                ELSE 'Неизвестно' 
                            END AS Status,
                            o.order_date as OrderTimestamp
                            FROM orders o 
                            INNER JOIN users u ON o.id_user = u.id_user 
                            ORDER BY o.order_date DESC";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Order order = new Order
                            {
                                Number = reader.GetInt32(0).ToString(),
                                Date = reader.GetString(1),
                                Client = reader.GetString(2),
                                Sum = reader.GetDecimal(3).ToString("N0") + " ₽",
                                Status = reader.GetString(4),
                                Actions = "Подробности",
                                OrderTimestamp = reader.GetDateTime(5).Ticks
                            };
                            AllOrdersList.Add(order);
                        }
                    }
                    ApplyFilters();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ApplyFilters()
        {
            if (AllOrdersList == null) return;

            string searchText = SearchOrderBox?.Text?.Trim() ?? "";
            string selectedStatus = (StatusFilterCombo?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Все";
            DateTime? selectedDate = DateFilterPicker?.SelectedDate;

            var filtered = AllOrdersList.Where(order =>
            {
                bool matchSearch = string.IsNullOrEmpty(searchText) ||
                                   order.Number.ToLower().Contains(searchText.ToLower());

                bool matchStatus = selectedStatus == "Все" || order.Status == selectedStatus;

                bool matchDate = true;
                if (selectedDate.HasValue)
                {
                    if (DateTime.TryParseExact(order.Date, "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime orderDate))
                    {
                        matchDate = orderDate.Date == selectedDate.Value.Date;
                    }
                }

                return matchSearch && matchStatus && matchDate;
            }).ToList();

            OrdersList.Clear();
            foreach (var order in filtered)
            {
                OrdersList.Add(order);
            }
        }

        private void SearchOrderBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void StatusFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void DateFilterPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void CatalogMenu_Click(object sender, RoutedEventArgs e)
        {
            CatalogWindow catalogWindow = new CatalogWindow();
            catalogWindow.Show();
            this.Close();
        }

        private void UsersMenu_Click(object sender, RoutedEventArgs e)
        {
            UsersWindow usersWindow = new UsersWindow();
            usersWindow.Show();
            this.Close();
        }

        private void StockMenu_Click(object sender, RoutedEventArgs e)
        {
            StockWindow stockWindow = new StockWindow();
            stockWindow.Show();
            this.Close();
        }

        private void AnalyticsMenu_Click(object sender, RoutedEventArgs e)
        {
            AnalyticsWindow analyticsWindow = new AnalyticsWindow();
            analyticsWindow.Show();
            this.Close();
        }

        private void PrintMenu_Click(object sender, RoutedEventArgs e)
        {
            PrintWindow printWindow = new PrintWindow();
            printWindow.Show();
            this.Close();
        }

        private void SettingsMenu_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Show();
            this.Close();
        }

        private void ExitMenu_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ProfileIcon_Click(object sender, RoutedEventArgs e)
        {
            ProfileWindow profileWindow = new ProfileWindow();
            profileWindow.Show();
            this.Close();
        }

        private void CreateOrderManually_Click(object sender, RoutedEventArgs e)
        {
            CreateOrderWindow createOrderWindow = new CreateOrderWindow();
            createOrderWindow.Show();
            this.Close();
        }

        private void SettingsIcon_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Show();
            this.Close();
        }

        private void NotificationIcon_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("У вас нет новых уведомлений", "Уведомления", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}