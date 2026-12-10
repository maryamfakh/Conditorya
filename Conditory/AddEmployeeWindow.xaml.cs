using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class AddEmployeeWindow : Window
    {
        public AddEmployeeWindow()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            string query = "SELECT id_role, role_name FROM roles WHERE role_name != 'customer'";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        RoleCombo.Items.Clear();
                        while (reader.Read())
                        {
                            ComboBoxItem item = new ComboBoxItem();
                            item.Content = reader.GetString(1);
                            item.Tag = reader.GetInt32(0);
                            RoleCombo.Items.Add(item);
                        }
                        if (RoleCombo.Items.Count > 0)
                            RoleCombo.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки ролей: " + ex.Message);
                }
            }
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            string username = FullNameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;
            bool autoGenerate = AutoGenerateCheck.IsChecked == true;

            if (autoGenerate)
            {
                password = GenerateRandomPassword();
                PasswordBox.Password = password;
            }

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Заполните ФИО и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ComboBoxItem selectedRole = RoleCombo.SelectedItem as ComboBoxItem;
            if (selectedRole == null || selectedRole.Tag == null)
            {
                MessageBox.Show("Выберите роль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int roleId = Convert.ToInt32(selectedRole.Tag);

            string query = @"INSERT INTO users (id_role, username, password_hash, phone, email, notifications_enabled) 
                             VALUES (@id_role, @username, @password_hash, @phone, @email, 1)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id_role", roleId);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password_hash", password);
                cmd.Parameters.AddWithValue("@phone", string.IsNullOrEmpty(phone) ? DBNull.Value : (object)phone);
                cmd.Parameters.AddWithValue("@email", string.IsNullOrEmpty(email) ? DBNull.Value : (object)email);

                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show($"Сотрудник успешно добавлен!\nЛогин: {username}\nПароль: {password}\nРоль: {selectedRole.Content}",
                                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        UsersWindow usersWindow = new UsersWindow();
                        usersWindow.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при добавлении", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                        MessageBox.Show("Пользователь с таким логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    else
                        MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private int GetNextUserId()
        {
            string query = "SELECT ISNULL(MAX(id_user), 0) + 1 FROM users";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private string GenerateRandomPassword()
        {
            Random rand = new Random();
            return "Temp" + rand.Next(1000, 9999).ToString();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            UsersWindow usersWindow = new UsersWindow();
            usersWindow.Show();
            this.Close();
        }
    }
}