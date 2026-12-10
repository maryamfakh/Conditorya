using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class EditProductWindow : Window
    {
        private int productId;

        public EditProductWindow(int id)
        {
            InitializeComponent();
            productId = id;
            LoadCategories();
            LoadProductData();
        }

        private void LoadCategories()
        {
            string query = "SELECT id_category, name FROM categories ORDER BY name";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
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
                }
            }
        }

        private void LoadProductData()
        {
            string query = @"SELECT p.name, p.price, p.weight, p.expiration_days, p.description, p.is_available, p.id_category
                             FROM products p WHERE p.id_product = @id";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", productId);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        ProductNameBox.Text = reader.GetString(0);
                        PriceBox.Text = reader.GetDecimal(1).ToString("N2");
                        WeightBox.Text = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        ShelfLifeBox.Text = reader.IsDBNull(3) ? "" : reader.GetInt32(3).ToString();
                        DescriptionBox.Text = reader.IsDBNull(4) ? "" : reader.GetString(4);
                        IsAvailableCheck.IsChecked = reader.GetBoolean(5);

                        int categoryId = reader.GetInt32(6);
                        SelectCategory(categoryId);
                    }
                }
            }
        }

        private void SelectCategory(int categoryId)
        {
            for (int i = 0; i < CategoryCombo.Items.Count; i++)
            {
                ComboBoxItem item = CategoryCombo.Items[i] as ComboBoxItem;
                if ((int)item.Tag == categoryId)
                {
                    CategoryCombo.SelectedIndex = i;
                    break;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ProductNameBox.Text) || string.IsNullOrEmpty(PriceBox.Text))
            {
                MessageBox.Show("Заполните название и цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceBox.Text, out decimal price))
            {
                MessageBox.Show("Введите корректную цену", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CategoryCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int categoryId = (int)((ComboBoxItem)CategoryCombo.SelectedItem).Tag;
            int shelfLife = string.IsNullOrEmpty(ShelfLifeBox.Text) ? 0 : int.Parse(ShelfLifeBox.Text);
            int isAvailable = IsAvailableCheck.IsChecked == true ? 1 : 0;

            string query = @"UPDATE products SET 
                             name = @name,
                             price = @price,
                             weight = @weight,
                             expiration_days = @shelfLife,
                             description = @description,
                             is_available = @isAvailable,
                             id_category = @categoryId
                             WHERE id_product = @id";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", productId);
                cmd.Parameters.AddWithValue("@name", ProductNameBox.Text);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@weight", string.IsNullOrEmpty(WeightBox.Text) ? DBNull.Value : (object)WeightBox.Text);
                cmd.Parameters.AddWithValue("@shelfLife", shelfLife);
                cmd.Parameters.AddWithValue("@description", string.IsNullOrEmpty(DescriptionBox.Text) ? DBNull.Value : (object)DescriptionBox.Text);
                cmd.Parameters.AddWithValue("@isAvailable", isAvailable);
                cmd.Parameters.AddWithValue("@categoryId", categoryId);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Товар успешно обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}