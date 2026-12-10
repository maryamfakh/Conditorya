using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace Conditory
{
    public partial class CreateSupplyWindow : Window
    {
        private ObservableCollection<SupplyIngredientItem> ingredientsList;
        private decimal totalAmount = 0;

        public class SupplyIngredientItem
        {
            public string Name { get; set; }
            public string Unit { get; set; }
            public string Quantity { get; set; }
            public string Price { get; set; }
            public string Total { get; set; }
        }

        public CreateSupplyWindow()
        {
            InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            ingredientsList = new ObservableCollection<SupplyIngredientItem>();
            IngredientsGrid.ItemsSource = ingredientsList;
            DatePicker.SelectedDate = DateTime.Now;

            SupplierBox.GotFocus += (s, e) =>
            {
                if (SupplierBox.Text == "Введите название поставщика")
                    SupplierBox.Text = "";
            };
            SupplierBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(SupplierBox.Text))
                    SupplierBox.Text = "Введите название поставщика";
            };
            SupplierBox.Text = "Введите название поставщика";
        }

        private void IngredientNameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (IngredientHint != null)
            {
                IngredientHint.Visibility = string.IsNullOrEmpty(IngredientNameBox.Text) ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void UnitPriceBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            CalculateTotalForNewItem();
        }

        private void CalculateTotalForNewItem()
        {
            if (QuantityBox == null || UnitPriceBox == null) return;

            if (decimal.TryParse(QuantityBox.Text, out decimal qty) && decimal.TryParse(UnitPriceBox.Text, out decimal price))
            {
                decimal total = qty * price;
            }
        }

        private void AddIngredient_Click(object sender, RoutedEventArgs e)
        {
            string ingredientName = IngredientNameBox.Text.Trim();

            if (string.IsNullOrEmpty(ingredientName))
            {
                MessageBox.Show("Введите название ингредиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(QuantityBox.Text) || !decimal.TryParse(QuantityBox.Text, out decimal quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество (больше 0)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrEmpty(UnitPriceBox.Text) || !decimal.TryParse(UnitPriceBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену (больше 0)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string unit = (UnitCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "кг";
            decimal total = quantity * price;

            SupplyIngredientItem newItem = new SupplyIngredientItem
            {
                Name = ingredientName,
                Unit = unit,
                Quantity = quantity.ToString("N3"),
                Price = price.ToString("N2") + " ₽",
                Total = total.ToString("N2") + " ₽"
            };

            ingredientsList.Add(newItem);
            UpdateTotalAmount();

            IngredientNameBox.Text = "";
            QuantityBox.Text = "1";
            UnitPriceBox.Text = "0";
            UnitCombo.SelectedIndex = 0;
        }

        private void RemoveIngredient_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            SupplyIngredientItem item = btn.Tag as SupplyIngredientItem;
            if (item != null)
            {
                ingredientsList.Remove(item);
                UpdateTotalAmount();
            }
        }

        private void UpdateTotalAmount()
        {
            totalAmount = 0;
            foreach (var item in ingredientsList)
            {
                string totalStr = item.Total.Replace(" ₽", "");
                if (decimal.TryParse(totalStr, out decimal total))
                {
                    totalAmount += total;
                }
            }
            TotalAmountText.Text = totalAmount.ToString("N2") + " ₽";
        }

        private void CreateSupply_Click(object sender, RoutedEventArgs e)
        {
            if (ingredientsList.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один ингредиент", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string supplierName = SupplierBox.Text.Trim();
            if (string.IsNullOrEmpty(supplierName) || supplierName == "Введите название поставщика")
                supplierName = "Неизвестный поставщик";

            DateTime supplyDate = DatePicker.SelectedDate ?? DateTime.Now;
            string status = (StatusCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Новая";

            string allIngredients = "";
            foreach (var item in ingredientsList)
            {
                allIngredients += $"{item.Name} ({item.Quantity} {item.Unit}), ";
            }
            allIngredients = allIngredients.TrimEnd(',', ' ');

            if (Owner is StockWindow stockWindow)
            {
                stockWindow.AddShipment(
                    supplyDate.ToString("dd.MM.yyyy"),
                    supplierName,
                    allIngredients,
                    ingredientsList.Count.ToString(),
                    totalAmount.ToString("N2") + " ₽"
                );
            }

            MessageBox.Show($"Поставка от {supplierName} оформлена!\nСумма: {totalAmount:N2} ₽\nИнгредиенты: {allIngredients}",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            StockWindow stockWindow = new StockWindow();
            stockWindow.Show();
            this.Close();
        }
    }
}