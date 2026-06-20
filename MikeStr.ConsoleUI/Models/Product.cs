namespace MikeStr.ConsoleUI.Models
{
    public class Product
    {
        public Product(
            string name,
            decimal price
        )
        {
            if(string.IsNullOrWhiteSpace(name))
                throw new Exception("Nome não foi inserido.");

            if(price <= 0)
                throw new Exception("Estoque inserido é menor ou igual a zero.");

            Name = name;
            Price = price;
        }
        public int CodProduct { get; set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }
        public void ChangePrice(decimal newPrice)
        {
            if(newPrice <= 0)
                throw new Exception("Preço inserido é menor ou igual a zero.");

            Price = newPrice;
        }
        public void ChangeName (string newName)
        {
            if(string.IsNullOrWhiteSpace(newName))
                throw new Exception("Nome não foi inserido.");

            Name = newName;
        }
        public void AddStock (int stock)
        {
            if(stock <= 0)
                throw new Exception("Estoque inserido é menor ou igual a zero.");
            
            Stock += stock;
        }
        public void RemoveStock (int stock)
        {
            if(stock <= 0)
                throw new Exception("Estoque inserido é menor ou igual a zero.");

            if(stock > Stock)
                throw new Exception("Estoque inserido é maior que o Estoque Disponível.");
            
            Stock -= stock;
        }
    }
}