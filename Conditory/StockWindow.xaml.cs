using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace Conditory
{
    public partial class StockWindow : Window
    {
        public ObservableCollection<StockItem> StockList { get; set; }
        public ObservableCollection<ShipmentItem> ShipmentsList { get; set; }

        public class ShipmentItem
        {
            public string Date { get; set; }
            public string Supplier { get; set; }
            public string Ingredient { get; set; }
            public string Quantity { get; set; }
            public string Total { get; set; }
            public string Status { get; set; }
        }

        public StockWindow()
        {
            InitializeComponent();
            StockList = new ObservableCollection<StockItem>();
            ShipmentsList = new ObservableCollection<ShipmentItem>();
            LoadStock();
            LoadShipments();

            if (StockDataGrid != null)
                StockDataGrid.ItemsSource = StockList;
            if (ShipmentsDataGrid != null)
                ShipmentsDataGrid.ItemsSource = ShipmentsList;
        }

        private void LoadStock()
        {
            StockList.Clear();
            // !!! НА ПОТОМ: Здесь будет SQL-запрос: SELECT ingredient_name, unit, current_stock, min_stock, last_delivery FROM ingredients

            // Пока используем тестовые данные для проверки интерфейса
            StockList.Add(new StockItem { Ingredient = "Мука пшеничная", Unit = "кг", Stock = "15.500", MinStock = "10.000", LastDelivery = "08.05.2026" });
            StockList.Add(new StockItem { Ingredient = "Сахар", Unit = "кг", Stock = "25.000", MinStock = "15.000", LastDelivery = "08.05.2026" });
            StockList.Add(new StockItem { Ingredient = "Масло сливочное", Unit = "кг", Stock = "8.200", MinStock = "5.000", LastDelivery = "07.05.2026" });
            StockList.Add(new StockItem { Ingredient = "Яйца", Unit = "шт", Stock = "180.000", MinStock = "200.000", LastDelivery = "06.05.2026" });
            StockList.Add(new StockItem { Ingredient = "Какао-порошок", Unit = "кг", Stock = "0.800", MinStock = "2.000", LastDelivery = "22.10.2025" });
            StockList.Add(new StockItem { Ingredient = "Сливки 33%", Unit = "л", Stock = "12.500", MinStock = "10.000", LastDelivery = "25.10.2025" });
        }

        private void LoadShipments()
        {
            ShipmentsList.Clear();
            // !!! НА ПОТОМ: Здесь будет SQL-запрос к таблице поставок (например, supplies или orders)

            // Пока используем тестовые данные
            ShipmentsList.Add(new ShipmentItem
            {
                Date = "10.05.2026",
                Supplier = "ООО КондитерСнаб",
                Ingredient = "Какао-порошок (10.000 кг)",
                Quantity = "10",
                Total = "12 000.00 ₽",
                Status = "Завершена"
            });
            ShipmentsList.Add(new ShipmentItem
            {
                Date = "08.05.2026",
                Supplier = "ИП Сладкий Мир",
                Ingredient = "Сливки 33% (20.000 л)",
                Quantity = "20",
                Total = "8 000.00 ₽",
                Status = "Завершена"
            });
        }

        public void AddShipment(string date, string supplier, string ingredient, string quantity, string total)
        {
            ShipmentsList.Insert(0, new ShipmentItem
            {
                Date = date,
                Supplier = supplier,
                Ingredient = ingredient,
                Quantity = quantity,
                Total = total,
                Status = "Завершена"
            });
        }

        private void CreateSupply_Click(object sender, RoutedEventArgs e)
        {
            CreateSupplyWindow createSupplyWindow = new CreateSupplyWindow();
            createSupplyWindow.Owner = this;
            createSupplyWindow.ShowDialog();
        }

        // --- Навигация (всё отлично, без изменений) ---
        private void MainMenu_Click(object sender, RoutedEventArgs e) { var w = new MainWindow(); w.Show(); this.Close(); }
        private void CatalogMenu_Click(object sender, RoutedEventArgs e) { var w = new CatalogWindow(); w.Show(); this.Close(); }
        private void OrdersMenu_Click(object sender, RoutedEventArgs e) { var w = new OrdersWindow(); w.Show(); this.Close(); }
        private void UsersMenu_Click(object sender, RoutedEventArgs e) { var w = new UsersWindow(); w.Show(); this.Close(); }
        private void AnalyticsMenu_Click(object sender, RoutedEventArgs e) { var w = new AnalyticsWindow(); w.Show(); this.Close(); }
        private void PrintMenu_Click(object sender, RoutedEventArgs e) { var w = new PrintWindow(); w.Show(); this.Close(); }
        private void SettingsMenu_Click(object sender, RoutedEventArgs e) { var w = new SettingsWindow(); w.Show(); this.Close(); }
        private void ExitMenu_Click(object sender, RoutedEventArgs e) { Application.Current.Shutdown(); }
        private void ProfileIcon_Click(object sender, RoutedEventArgs e) { var w = new ProfileWindow(); w.Show(); this.Close(); }
        private void SettingsIcon_Click(object sender, RoutedEventArgs e) { var w = new SettingsWindow(); w.Show(); this.Close(); }
        private void NotificationIcon_Click(object sender, RoutedEventArgs e) { MessageBox.Show("У вас нет новых уведомлений", "Уведомления", MessageBoxButton.OK, MessageBoxImage.Information); }
    }
}