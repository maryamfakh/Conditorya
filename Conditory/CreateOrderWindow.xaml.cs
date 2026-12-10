using System;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class CreateOrderWindow : Window
    {
        private class ClientItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        private class ProductItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
        }

        private class PaymentItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        private class ConfectioneryItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
        }

        public CreateOrderWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            LoadClients();
            LoadProducts();
            LoadPayments();
            LoadConfectioneries();
        }

        private void LoadClients()
        {
            string query = "SELECT id_user, username FROM users WHERE id_role != 1 ORDER BY username";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    ClientCombo.Items.Clear();
                    while (reader.Read())
                    {
                        ClientCombo.Items.Add(new ClientItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
                ClientCombo.DisplayMemberPath = "Name";
                ClientCombo.SelectedValuePath = "Id";
                ClientCombo.SelectedIndex = -1;
            }
        }

        private void LoadProducts()
        {
            string query = "SELECT id_product, name, price FROM products WHERE is_available = 1 ORDER BY name";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    ProductCombo.Items.Clear();
                    while (reader.Read())
                    {
                        ProductCombo.Items.Add(new ProductItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2)
                        });
                    }
                }
                ProductCombo.DisplayMemberPath = "Name";
                ProductCombo.SelectedValuePath = "Id";
                ProductCombo.SelectedIndex = -1;
            }
        }

        private void LoadPayments()
        {
            string query = "SELECT id_payment_method, name FROM payment_methods WHERE is_active = 1 ORDER BY name";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    PaymentCombo.Items.Clear();
                    while (reader.Read())
                    {
                        PaymentCombo.Items.Add(new PaymentItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
                PaymentCombo.DisplayMemberPath = "Name";
                PaymentCombo.SelectedValuePath = "Id";
                if (PaymentCombo.Items.Count > 0)
                    PaymentCombo.SelectedIndex = 0;
            }
        }

        private void LoadConfectioneries()
        {
            string query = "SELECT id_confectionery, name FROM confectioneries WHERE is_active = 1 ORDER BY name";
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    ConfectioneryCombo.Items.Clear();
                    while (reader.Read())
                    {
                        ConfectioneryCombo.Items.Add(new ConfectioneryItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1)
                        });
                    }
                }
                ConfectioneryCombo.DisplayMemberPath = "Name";
                ConfectioneryCombo.SelectedValuePath = "Id";
                if (ConfectioneryCombo.Items.Count > 0)
                    ConfectioneryCombo.SelectedIndex = 0;
            }
        }

        private void ProductCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductCombo.SelectedItem != null)
            {
                ProductItem selected = ProductCombo.SelectedItem as ProductItem;
                if (selected != null)
                {
                    PricePerUnitBox.Text = selected.Price.ToString("N2") + " ₽";
                    CalculateTotal();
                }
            }
        }

        private void QuantityBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            if (PricePerUnitBox == null || QuantityBox == null || TotalBox == null) return;
            if (string.IsNullOrEmpty(PricePerUnitBox.Text) || string.IsNullOrEmpty(QuantityBox.Text)) return;

            string priceStr = PricePerUnitBox.Text.Replace(" ₽", "");

            if (decimal.TryParse(priceStr, out decimal price) && int.TryParse(QuantityBox.Text, out int qty) && qty > 0)
            {
                TotalBox.Text = (price * qty).ToString("N2") + " ₽";
            }
            else
            {
                TotalBox.Text = "0.00 ₽";
            }
        }

        private void CreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (ClientCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ProductCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (PaymentCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите способ оплаты", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (ConfectioneryCombo.SelectedItem == null)
            {
                MessageBox.Show("Выберите точку самовывоза", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ClientItem selectedClient = ClientCombo.SelectedItem as ClientItem;
            ProductItem selectedProduct = ProductCombo.SelectedItem as ProductItem;
            PaymentItem selectedPayment = PaymentCombo.SelectedItem as PaymentItem;
            ConfectioneryItem selectedConfectionery = ConfectioneryCombo.SelectedItem as ConfectioneryItem;

            if (selectedClient == null || selectedProduct == null || selectedPayment == null || selectedConfectionery == null)
            {
                MessageBox.Show("Ошибка получения данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int userId = selectedClient.Id;
            int productId = selectedProduct.Id;
            decimal unitPrice = selectedProduct.Price;
            int paymentId = selectedPayment.Id;
            int confectioneryId = selectedConfectionery.Id;
            int quantity = int.Parse(QuantityBox.Text);
            decimal totalAmount = decimal.Parse(TotalBox.Text.Replace(" ₽", ""));
            DateTime pickupDateTime = DateTime.Now.AddHours(2);

            string insertOrder = @"INSERT INTO orders (id_user, id_confectionery, order_date, pickup_datetime, total_amount, status, id_payment_method, id_card) 
                                   VALUES (@id_user, @id_confectionery, @order_date, @pickup_datetime, @total_amount, 0, @id_payment_method, NULL);
                                   SELECT SCOPE_IDENTITY();";

            string insertOrderItem = @"INSERT INTO order_items (id_order, id_product, quantity, unit_price) 
                                       VALUES (@id_order, @id_product, @quantity, @unit_price)";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    SqlCommand cmdOrder = new SqlCommand(insertOrder, conn, transaction);
                    cmdOrder.Parameters.AddWithValue("@id_user", userId);
                    cmdOrder.Parameters.AddWithValue("@id_confectionery", confectioneryId);
                    cmdOrder.Parameters.AddWithValue("@order_date", DateTime.Now);
                    cmdOrder.Parameters.AddWithValue("@pickup_datetime", pickupDateTime);
                    cmdOrder.Parameters.AddWithValue("@total_amount", totalAmount);
                    cmdOrder.Parameters.AddWithValue("@id_payment_method", paymentId);

                    int orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());

                    SqlCommand cmdItem = new SqlCommand(insertOrderItem, conn, transaction);
                    cmdItem.Parameters.AddWithValue("@id_order", orderId);
                    cmdItem.Parameters.AddWithValue("@id_product", productId);
                    cmdItem.Parameters.AddWithValue("@quantity", quantity);
                    cmdItem.Parameters.AddWithValue("@unit_price", unitPrice);
                    cmdItem.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show($"Заказ №{orderId} успешно создан!\nСумма: {totalAmount:N2} ₽",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    OrdersWindow ordersWindow = new OrdersWindow();
                    ordersWindow.Show();
                    this.Close();
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Ошибка при создании заказа: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow ordersWindow = new OrdersWindow();
            ordersWindow.Show();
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