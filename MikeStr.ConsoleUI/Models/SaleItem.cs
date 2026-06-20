using MikeStr.ConsoleUI.Enum;

namespace MikeStr.ConsoleUI.Models
{
    public class SaleItem
    {
        public SaleItem(
            Product product,
            int quantity
        )
        {
            if(product is null)
                throw new Exception();

            if(quantity <= 0)
                throw new Exception();

            Product = product;
            Price = Product.Price;
            DiscountPercentage = 0;
            Status = SaleItemStatus.Active;
            Quantity = quantity;
        }
        public Product Product { get; }
        public decimal Price { get; private set; }
        public int DiscountPercentage { get; private set; }
        public SaleItemStatus Status { get; private set; }
        public int Quantity { get; private set; }
        public decimal TotalValue => (Price - (Price*DiscountPercentage/100)) * Quantity;   
        public void IncreaseQuantity(int quantity)
        {
            if(quantity <= 0)
                throw new Exception();

            Quantity += quantity;
        }
        public void AddDiscount(int percentage)
        {            
            if(percentage <= 0 || percentage > 100)
                throw new Exception();

            DiscountPercentage = percentage;
        }
        public void CancelItem()
        {
            Status = SaleItemStatus.Cancelled;
        }
    }
}