using System;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Order> OrdersList { get; set; }
        public ObservableCollection<NotificationItem> NotificationsList { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            OrdersList = new ObservableCollection<Order>();
            NotificationsList = new ObservableCollection<NotificationItem>();

            // Загружаем данные (пока могут быть ошибки, если БД не подключена, но на этапе верстки это нормально)
            LoadLastOrders();
            LoadNotifications();

            if (LastOrdersDataGrid != null)
            {
                LastOrdersDataGrid.ItemsSource = OrdersList;
            }
            if (NotificationsListBox != null)
            {
                NotificationsListBox.ItemsSource = NotificationsList;
            }
        }

        private void LoadLastOrders()
        {
            OrdersList.Clear();

            // !!! ВНИМАНИЕ: Этот запрос нужно будет адаптировать в конце под наши таблицы Orders и UserItems !!!
            string query = @"SELECT TOP 5 o.id_order, 
                            FORMAT(o.order_date, 'dd.MM.yyyy') as OrderDate,
                            u.username as ClientName,
                            o.total_amount,
                            CASE o.status 
                                WHEN 0 THEN 'Новый' 
                                WHEN 1 THEN 'Готов' 
                                WHEN 2 THEN 'Выдан' 
                                ELSE 'Неизвестно' 
                            END AS Status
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
                            OrdersList.Add(new Order
                            {
                                Number = reader.GetInt32(0).ToString(),
                                Date = reader.GetString(1),
                                Client = reader.GetString(2),
                                Sum = reader.GetDecimal(3).ToString("N0") + " ₽",
                                Status = reader.GetString(4),
                                Actions = "Подробности"
                            });
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Пока БД не подключена, эта ошибка ожидаема. В конце мы это исправим.
                    // MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LoadNotifications()
        {
            NotificationsList.Clear();

            NotificationsList.Add(new NotificationItem
            {
                Title = "Низкий запас ингредиентов",
                Message = "Какао-порошок ниже минимального запаса. Срочно закажите поставку!",
                Time = "Сегодня, 10:30"
            });
            NotificationsList.Add(new NotificationItem
            {
                Title = "Новый заказ",
                Message = "Заказ №3 создан клиентом ivan_sweet на сумму 380 ₽",
                Time = "Сегодня, 09:15"
            });
            NotificationsList.Add(new NotificationItem
            {
                Title = "Готов к выдаче",
                Message = "Заказ №2 готов к выдаче в точке 'Эйфория на Карла Маркса'",
                Time = "Вчера, 18:45"
            });

            if (EmptyNotificationsText != null)
            {
                EmptyNotificationsText.Visibility = NotificationsList.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
            }
            if (NotificationsListBox != null)
            {
                NotificationsListBox.Visibility = NotificationsList.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            }
        }

        private void NotificationIcon_Click(object sender, RoutedEventArgs e)
        {
            LoadNotifications();
            NotificationsPopup.IsOpen = !NotificationsPopup.IsOpen;
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e) { }

        private void CatalogMenu_Click(object sender, RoutedEventArgs e)
        {
            CatalogWindow catalogWindow = new CatalogWindow();
            catalogWindow.Show();
            this.Close(); // См. важный совет ниже!
        }

        private void OrdersMenu_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.Show();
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
    }

    public class NotificationItem
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string Time { get; set; }
    }
}