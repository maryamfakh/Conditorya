using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class CatalogWindow : Window
    {
        public ObservableCollection<CatalogItem> ProductsList { get; set; }
        private ObservableCollection<CatalogItem> AllProductsList { get; set; }

        public CatalogWindow()
        {
            InitializeComponent();
            ProductsList = new ObservableCollection<CatalogItem>();
            AllProductsList = new ObservableCollection<CatalogItem>();
            LoadProducts();

            if (ProductsDataGrid != null)
            {
                ProductsDataGrid.ItemsSource = ProductsList;
            }
        }

        private void LoadProducts()
        {
            ProductsList.Clear();
            AllProductsList.Clear();

            // !!! НА ПОТОМ: Этот запрос нужно будет заменить на простой SELECT из таблицы CatalogItems !!!
            string query = @"SELECT p.id_product, p.name, c.name as Category_name, 
                            p.price, p.weight, p.expiration_days,
                            CASE WHEN p.is_available = 1 THEN 'Да' ELSE 'Нет' END AS Availability
                            FROM products p
                            LEFT JOIN categories c ON p.id_category = c.id_category
                            ORDER BY p.id_product";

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
                            var item = new CatalogItem
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Category = reader.GetString(2),
                                Price = reader.GetDecimal(3).ToString("N0") + " ₽",
                                Weight = reader.IsDBNull(4) ? "—" : reader.GetString(4),
                                ShelfLife = reader.IsDBNull(5) ? "—" : reader.GetInt32(5).ToString() + " дн",
                                Availability = reader.GetString(6)
                            };
                            ProductsList.Add(item);
                            AllProductsList.Add(item);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    // Пока БД не подключена, ошибку можно игнорировать или закомментировать
                    // MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            int productId = (int)btn.Tag;

            MessageBoxResult result = MessageBox.Show($"Вы уверены, что хотите удалить товар ID: {productId}?",
                                                       "Подтверждение удаления",
                                                       MessageBoxButton.YesNo,
                                                       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // !!! НА ПОТОМ: Здесь будет простой DELETE FROM CatalogItems WHERE Id = @id !!!
                        string deleteProductQuery = "DELETE FROM products WHERE id_product = @id";
                        SqlCommand cmdProduct = new SqlCommand(deleteProductQuery, conn, transaction);
                        cmdProduct.Parameters.AddWithValue("@id", productId);
                        int rows = cmdProduct.ExecuteNonQuery();

                        transaction.Commit();

                        if (rows > 0)
                        {
                            MessageBox.Show("Товар успешно удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            LoadProducts();
                        }
                        else
                        {
                            MessageBox.Show("Товар не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void FilterByCategory_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            string category = btn.Tag.ToString();

            ProductsList.Clear();
            foreach (var item in AllProductsList)
            {
                if (item.Category == category)
                {
                    ProductsList.Add(item);
                }
            }
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            ProductsList.Clear();
            foreach (var item in AllProductsList)
            {
                ProductsList.Add(item);
            }
        }

        private void EditProduct_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            int productId = (int)btn.Tag;

            EditProductWindow editWindow = new EditProductWindow(productId);
            editWindow.ShowDialog();
            LoadProducts();
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            AddProductWindow addProductWindow = new AddProductWindow();
            addProductWindow.ShowDialog();
            LoadProducts();
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e) { var w = new MainWindow(); w.Show(); this.Close(); }
        private void OrdersMenu_Click(object sender, RoutedEventArgs e) { var w = new OrdersWindow(); w.Show(); this.Close(); }
        private void UsersMenu_Click(object sender, RoutedEventArgs e) { var w = new UsersWindow(); w.Show(); this.Close(); }
        private void StockMenu_Click(object sender, RoutedEventArgs e) { var w = new StockWindow(); w.Show(); this.Close(); }
        private void AnalyticsMenu_Click(object sender, RoutedEventArgs e) { var w = new AnalyticsWindow(); w.Show(); this.Close(); }
        private void PrintMenu_Click(object sender, RoutedEventArgs e) { var w = new PrintWindow(); w.Show(); this.Close(); }
        private void SettingsMenu_Click(object sender, RoutedEventArgs e) { var w = new SettingsWindow(); w.Show(); this.Close(); }
        private void ExitMenu_Click(object sender, RoutedEventArgs e) { Application.Current.Shutdown(); }
        private void ProfileIcon_Click(object sender, RoutedEventArgs e) { var w = new ProfileWindow(); w.Show(); this.Close(); }
        private void SettingsIcon_Click(object sender, RoutedEventArgs e) { var w = new SettingsWindow(); w.Show(); this.Close(); }
        private void NotificationIcon_Click(object sender, RoutedEventArgs e) { MessageBox.Show("У вас нет новых уведомлений", "Уведомления", MessageBoxButton.OK, MessageBoxImage.Information); }
    }
}