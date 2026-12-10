using System;
using System.Data.SqlClient;
using System.Windows;

namespace Conditory
{
    public partial class UserInfoWindow : Window
    {
        public UserInfoWindow(int userId)
        {
            InitializeComponent();
            LoadUserInfo(userId);
        }

        private void LoadUserInfo(int userId)
        {
            string query = @"SELECT u.id_user, u.username, u.email, u.phone, r.role_name,
                            CASE WHEN u.notifications_enabled = 1 THEN 'Активен' ELSE 'Заблокирован' END AS Status
                            FROM users u 
                            INNER JOIN roles r ON u.id_role = r.id_role
                            WHERE u.id_user = @userId";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@userId", userId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            IdText.Text = reader.GetInt32(0).ToString();
                            UsernameText.Text = reader.GetString(1);
                            EmailText.Text = reader.IsDBNull(2) ? "—" : reader.GetString(2);
                            PhoneText.Text = reader.IsDBNull(3) ? "—" : reader.GetString(3);
                            RoleText.Text = reader.GetString(4);
                            StatusText.Text = reader.GetString(5);
                        }
                        else
                        {
                            MessageBox.Show("Пользователь не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            this.Close();
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}