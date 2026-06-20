namespace MikeStr.ConsoleUI.Models
{
    public class Company
    {
        public List<Customer> Customers { get; } = [];
        public List<Product> Products { get; } = [];
        public List<Sale> Sales { get; } = [];
    }
}