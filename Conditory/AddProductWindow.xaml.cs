using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class AddProductWindow : Window
    {
        public AddProductWindow()
        {
            InitializeComponent();
            LoadCategories();
        }

        private void LoadCategories()
        {
            string query = "SELECT id_category, name FROM categories ORDER BY name";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        CategoryCombo.Items.Clear();
                        while (reader.Read())
                        {
                            ComboBoxItem item = new ComboBoxItem();
                            item.Content = reader.GetString(1);
                            item.Tag = reader.GetInt32(0);
                            CategoryCombo.Items.Add(item);
                        }
                        if (CategoryCombo.Items.Count > 0)
                            CategoryCombo.SelectedIndex = 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
                }
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            string productName = ProductNameBox.Text.Trim();
            string priceText = PriceBox.Text.Trim();
            string weight = WeightBox.Text.Trim();
            string shelfLifeText = ShelfLifeBox.Text.Trim();
            string description = DescriptionBox.Text.Trim();

   
            int imageResId = 0;
            string imageResIdText = ImageResIdBox.Text.Trim();
            if (!string.IsNullOrEmpty(imageResIdText))
            {
                int.TryParse(imageResIdText, out imageResId);
            }

            if (string.IsNullOrEmpty(productName) || string.IsNullOrEmpty(priceText))
            {
                MessageBox.Show("Заполните название товара и цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(priceText, out decimal price))
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ComboBoxItem selectedCategory = CategoryCombo.SelectedItem as ComboBoxItem;
            if (selectedCategory == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int categoryId = (int)selectedCategory.Tag;
            int shelfLife = string.IsNullOrEmpty(shelfLifeText) ? 0 : int.Parse(shelfLifeText);
            int isAvailable = 1;

            
            string query = @"INSERT INTO products (name, price, weight, expiration_days, description, is_available, id_category, image_res_id) 
                             VALUES (@name, @price, @weight, @expiration_days, @description, @is_available, @id_category, @image_res_id);
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", productName);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@weight", string.IsNullOrEmpty(weight) ? DBNull.Value : (object)weight);
                    cmd.Parameters.AddWithValue("@expiration_days", shelfLife);
                    cmd.Parameters.AddWithValue("@description", string.IsNullOrEmpty(description) ? DBNull.Value : (object)description);
                    cmd.Parameters.AddWithValue("@is_available", isAvailable);
                    cmd.Parameters.AddWithValue("@id_category", categoryId);
                    cmd.Parameters.AddWithValue("@image_res_id", imageResId == 0 ? DBNull.Value : (object)imageResId);

                    int newId = Convert.ToInt32(cmd.ExecuteScalar());

                    string ingredientName = IngredientBox.Text.Trim();
                    if (!string.IsNullOrEmpty(ingredientName))
                    {
                        string quantity = QuantityBox.Text.Trim();
                        string unit = (UnitCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "шт";

                        int ingredientId = GetOrCreateIngredient(ingredientName, unit);
                        if (ingredientId > 0 && decimal.TryParse(quantity, out decimal qty))
                        {
                            AddProductComposition(newId, ingredientId, qty);
                        }
                    }

                    MessageBox.Show($"Товар \"{productName}\" успешно добавлен!\nID: {newId}\nID изображения: {(imageResId == 0 ? "не указан" : imageResId.ToString())}",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    this.DialogResult = true;
                    this.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Ошибка при добавлении товара: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private int GetOrCreateIngredient(string name, string unit)
        {
            string checkQuery = "SELECT id_ingredient FROM ingredients WHERE ingredient_name = @name";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@name", name);
                object result = checkCmd.ExecuteScalar();

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }

                string insertQuery = @"INSERT INTO ingredients (ingredient_name, unit, current_stock) 
                                       VALUES (@name, @unit, 0);
                                       SELECT SCOPE_IDENTITY();";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@name", name);
                insertCmd.Parameters.AddWithValue("@unit", unit);
                return Convert.ToInt32(insertCmd.ExecuteScalar());
            }
        }

        private void AddProductComposition(int productId, int ingredientId, decimal quantity)
        {
            string query = @"INSERT INTO product_composition (id_product, id_ingredient, quantity) 
                             VALUES (@productId, @ingredientId, @quantity)";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@productId", productId);
                cmd.Parameters.AddWithValue("@ingredientId", ingredientId);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.ExecuteNonQuery();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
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