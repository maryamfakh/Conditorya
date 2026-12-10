using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class UsersWindow : Window
    {
        public ObservableCollection<UserItem> UsersList { get; set; }
        private ObservableCollection<UserItem> AllUsersList { get; set; }

        public UsersWindow()
        {
            InitializeComponent();

            UsersList = new ObservableCollection<UserItem>();
            AllUsersList = new ObservableCollection<UserItem>();

            LoadUsers();

            if (UsersDataGrid != null)
            {
                UsersDataGrid.ItemsSource = UsersList;
            }
        }

        private void LoadUsers()
        {
            if (AllUsersList == null) AllUsersList = new ObservableCollection<UserItem>();
            if (UsersList == null) UsersList = new ObservableCollection<UserItem>();

            AllUsersList.Clear();
            UsersList.Clear();

            string query = @"SELECT u.id_user, u.username, u.email, r.role_name, 
                            CASE WHEN u.notifications_enabled = 1 THEN 'Активен' ELSE 'Заблокирован' END AS Status 
                            FROM users u 
                            INNER JOIN roles r ON u.id_role = r.id_role
                            ORDER BY u.id_user";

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
                            var item = new UserItem
                            {
                                Id = reader.GetInt32(0),
                                FullName = reader.GetString(1),
                                Email = reader.IsDBNull(2) ? "—" : reader.GetString(2),
                                Role = reader.GetString(3),
                                Status = reader.GetString(4)
                            };
                            AllUsersList.Add(item);
                            UsersList.Add(item);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RoleFilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (RoleFilterCombo.SelectedItem == null || UsersList == null || AllUsersList == null) return;

            ComboBoxItem selected = RoleFilterCombo.SelectedItem as ComboBoxItem;
            if (selected == null) return;

            string filter = selected.Content.ToString();

            UsersList.Clear();

            foreach (var user in AllUsersList)
            {
                bool show = false;

                switch (filter)
                {
                    case "Все":
                        show = true;
                        break;
                    case "Администраторы":
                        show = user.Role == "admin";
                        break;
                    case "Клиенты":
                        show = user.Role == "customer";
                        break;
                    case "Сотрудники склада":
                        show = user.Role == "warehouseer";
                        break;
                    case "Кассиры":
                        show = user.Role == "cashier";
                        break;
                    default:
                        show = true;
                        break;
                }

                if (show)
                {
                    UsersList.Add(user);
                }
            }
        }

        private void ViewUser_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            int userId = (int)btn.Tag;

            UserInfoWindow infoWindow = new UserInfoWindow(userId);
            infoWindow.ShowDialog();
        }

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

        private void OrdersMenu_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.Show();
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

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            AddEmployeeWindow addEmployeeWindow = new AddEmployeeWindow();
            addEmployeeWindow.ShowDialog();
            LoadUsers();
            RoleFilterCombo_SelectionChanged(null, null);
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