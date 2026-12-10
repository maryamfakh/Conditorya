using System.Data.SqlClient;
using System.Windows;

namespace Conditory
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            UpdateLoginHint();
            UpdatePasswordHint();
        }

        private void LoginBox_GotFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            LoginHint.Visibility = Visibility.Collapsed;
        }

        private void LoginBox_LostFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            UpdateLoginHint();
        }

        private void LoginBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            UpdateLoginHint();
        }

        private void UpdateLoginHint()
        {
            if (string.IsNullOrEmpty(LoginBox.Text))
                LoginHint.Visibility = Visibility.Visible;
            else
                LoginHint.Visibility = Visibility.Collapsed;
        }

        private void PasswordBox_GotFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            PasswordHint.Visibility = Visibility.Collapsed;
        }

        private void PasswordBox_LostFocus(object sender, System.Windows.RoutedEventArgs e)
        {
            UpdatePasswordHint();
        }

        private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
        {
            UpdatePasswordHint();
        }

        private void UpdatePasswordHint()
        {
            if (string.IsNullOrEmpty(PasswordBox.Password))
                PasswordHint.Visibility = Visibility.Visible;
            else
                PasswordHint.Visibility = Visibility.Collapsed;
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных!\nПроверьте настройки подключения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

           
            string query = @"SELECT u.id_user, u.username, r.role_name 
                     FROM users u 
                     INNER JOIN roles r ON u.id_role = r.id_role
                     WHERE u.username = @Username AND u.password_hash = @Password";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int userId = reader.GetInt32(0);
                            string userName = reader.GetString(1);
                            string role = reader.GetString(2);


                            App.Current.Properties["UserId"] = userId;
                            App.Current.Properties["UserName"] = userName;
                            App.Current.Properties["UserRole"] = role;

                            MessageBox.Show($"Добро пожаловать, {userName}!\nРоль: {role}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                            MainWindow mainWindow = new MainWindow();
                            mainWindow.Show();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин или пароль", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    
    }
}