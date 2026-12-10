namespace Conditory
{
    public class Order
    {
        public int Id { get; set; }
        public string Number { get; set; }
        public string Date { get; set; }
        public string Client { get; set; }
        public string Sum { get; set; }
        public string Status { get; set; }
        public string Actions { get; set; }
        public long OrderTimestamp { get; set; }
    }

    public class CatalogItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string Price { get; set; }
        public string Weight { get; set; }
        public string ShelfLife { get; set; }
        public string Availability { get; set; }
        public string Actions { get; set; }
    }

    public class UserItem
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Status { get; set; }
        public string Actions { get; set; }
    }

    public class StockItem
    {
        public string Ingredient { get; set; }
        public string Unit { get; set; }
        public string Stock { get; set; }
        public string MinStock { get; set; }
        public string LastDelivery { get; set; }
    }

    public class SupplyItem
    {
        public string Ingredient { get; set; }
        public string Unit { get; set; }
        public string Quantity { get; set; }
        public string Price { get; set; }
        public string Total { get; set; }
    }
}