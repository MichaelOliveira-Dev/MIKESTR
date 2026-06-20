using MikeStr.ConsoleUI.Models;

namespace MikeStr.ConsoleUI
{
    public class ProductActions
    {
        public void RegisterProduct(Company company)
        {
            bool isValid = true;
            do
            {
                Console.WriteLine("-- Cadastrar produto --");
                Console.Write("Nome: ");
                var name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("Nome não foi preenchido!");
                    isValid = false;
                }
                else if (!string.IsNullOrWhiteSpace(name))
                {
                    do
                    {
                        Console.Write("Preço: ");
                        var priceInput = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(priceInput))
                        {
                            Console.WriteLine("Preço não foi preenchido!");                            
                        } else
                        {                            
                            if (decimal.TryParse(priceInput, out decimal price))
                            {
                                if(price < 0)
                                {
                                    Console.WriteLine("Valor inválido!");
                                    isValid = false;                                
                                } else if (price > 0)
                                {
                                    company.Products.Add(new Product(name, price));
                                    Console.WriteLine("Produto cadastrado com sucesso!");
                                    isValid = true;
                                }
                            } else
                            {
                                Console.WriteLine("O valor inserido não é um número");
                                isValid = false;
                            }
                        }
                    } while(!isValid);
                }

            } while(!isValid);
        }
        public void ListProducts(Company company)
        {
            
            Console.WriteLine("-- Listar Produtos --");
            Console.WriteLine("---------------------");
            foreach (Product product in company.Products)
            {
                Console.WriteLine($"Nome: {product.Name}");
                Console.WriteLine($"Preço: {product.Price}");
                Console.WriteLine($"-----------------------");
            }
            Console.WriteLine("Aperte ENTER para retornar ao menu.");
            Console.ReadLine();
        }
    }
}