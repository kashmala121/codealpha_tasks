namespace EcommerceStore.Models.ViewModels
{
    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new();

        public decimal SubTotal => Items.Sum(i => i.LineTotal);
        public decimal TaxAmount => Math.Round(SubTotal * TaxRate, 2);
        public decimal ShippingCharge => SubTotal == 0 || SubTotal >= FreeShippingThreshold ? 0 : FlatShippingCharge;
        public decimal GrandTotal => SubTotal + TaxAmount + ShippingCharge;
        public int TotalItemCount => Items.Sum(i => i.Quantity);
        public bool IsEmpty => Items.Count == 0;

        public decimal TaxRate { get; set; } = 0.08m;
        public decimal FlatShippingCharge { get; set; } = 5.99m;
        public decimal FreeShippingThreshold { get; set; } = 75.00m;
    }

    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSlug { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableStock { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
