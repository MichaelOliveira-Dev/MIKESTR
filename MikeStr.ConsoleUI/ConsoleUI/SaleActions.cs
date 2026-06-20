using MikeStr.ConsoleUI.Models;

namespace MikeStr.ConsoleUI
{
    public class SaleActions
    {

        public void RegisterSale(Company company)
        {               
            Console.WriteLine("-- Registrar venda --");
            Console.WriteLine("---------------------");
            Console.WriteLine("-- Selecione o cliente --");

            Customer customer = SelectCustomer(company);
                
            Sale sale = new Sale(customer);
            bool moreProducts = true;
            do
            {
                Console.WriteLine("-- Selecione o produto --");
                        
                Product product = SelectProduct(company);

                AskQuantity(product, sale);

                    Console.WriteLine("Você quer adicionar mais algum produto?");
                    Console.WriteLine("1 - Sim");                                
                    Console.WriteLine("2 - Não");
                    var selectedOption = Console.ReadLine();
                    switch(selectedOption)
                    {
                        case "1":
                            moreProducts = true;
                            break;
                        case "2":
                            moreProducts = false;
                            break;
                        default:
                            Console.WriteLine("Opção inválida");
                            break;
                    }
            }while(moreProducts);
            try
            {
                sale.Finalize();
                company.Sales.Add(sale);
                Console.WriteLine("A compra foi bem sucedida!");                           
            } catch(Exception ex)
            {
                Console.WriteLine("Algo deu errado:");
                Console.WriteLine(ex.Message);
                sale.Cancel();
                company.Sales.Add(sale);
                Console.WriteLine("A compra foi cancelada!");
                Console.WriteLine("-----------------------");
                Console.WriteLine("Aperte ENTER para voltar ao menu.");
                Console.ReadLine(); 
            }
    }

        public void ListSales(Company company)
        {
            Console.WriteLine("-- Listar vendas --");
            Console.WriteLine("---------------------");
            foreach (Sale sale in company.Sales)
            {
                Console.WriteLine($"Nome do cliente: {sale.Customer.Name}");
                Console.WriteLine($"Produtos comprados:");
                int index = 1;
                foreach(SaleItem item in sale.Items)
                {
                    Console.WriteLine($"| {index} | {item.Product.Name} | {item.Quantity} | R${item.Price} | {item.Status}");
                    index++;
                }
                Console.WriteLine($"Valor Total: R${sale.TotalValue}");
                Console.WriteLine($"-----------------------");
            }
            Console.WriteLine("0 - Voltar");
            Console.ReadLine();
        }

        private Customer SelectCustomer(Company company)
        {
            int index = 1;
            bool isValid = true;

            foreach(Customer customer in company.Customers)
            {
                Console.WriteLine($"{index} | Nome: {customer.Name} | Email: {customer.Email}");
                index++;
            }
            do
            {
                var selectedOption = Console.ReadLine();
                if (!int.TryParse(selectedOption, out int customerIndex))
                {
                    Console.WriteLine("Você não digitou um número. Digite novamente:");
                    isValid = false;
                } else if (customerIndex <= 0 || customerIndex > company.Customers.Count())
                {
                    Console.WriteLine("Você não digitou um número válido. Digite novamente:");
                    isValid = false;                    
                } else
                {   
                    Customer customer = company.Customers[customerIndex-1];
                    Console.WriteLine($"Cliente selecionado: {customer.Name}");
                    isValid = true;
                    return customer;
                }  

            } while (!isValid);

            return null;
        }
        private Product SelectProduct(Company company)
        {
            bool isValid = true;
            int index = 1;
            foreach(Product product in company.Products)
            {
                Console.WriteLine($"{index} | Nome: {product.Name} | Preço: {product.Price} | Estoque disponível: {product.Stock}");
                index++;                                
            }

            do
            {
                isValid = true;
                var selectedOption = Console.ReadLine();
                if (!int.TryParse(selectedOption, out int productIndex))
                {
                    Console.WriteLine("Você não digitou um número. Digite novamente:");
                    isValid = false;
                } else if (productIndex <= 0 || productIndex > company.Products.Count())
                {
                    Console.WriteLine("Você não digitou um número válido. Digite novamente:");
                    isValid = false;
                } else
                {
                    Product product = company.Products[productIndex-1];
                    Console.WriteLine($"Produto selecionado: {company.Products[productIndex-1].Name}");
                    return company.Products[productIndex-1];
                }
            } while (!isValid);

            return null;
        }

        public void AskQuantity(Product product, Sale sale)
        {         
            bool isValid = true;
            do
            {
                Console.Write("Quantidade: ");
                var quantityInput = Console.ReadLine();
                if (!int.TryParse(quantityInput, out int quantity))
                {
                    Console.WriteLine("Você não digitou um número.");
                    isValid = false;
                } else if (quantity < 0)
                {
                    Console.WriteLine("Você não digitou um número válido.");
                    isValid = false;                    
                } else
                {                
                    AddProduct(product, sale, quantity);
                    isValid = true;
                }                
            }while (!isValid);
            
        }

        public void AddProduct(Product product, Sale sale, int quantity)
        {            
            bool addItem = true;
            foreach(SaleItem item in sale.Items)
            {
                if(product == item.Product)
                {
                    item.IncreaseQuantity(quantity);
                    addItem = false;
                }
            }

            if (addItem)
            {
                sale.AddItem(new SaleItem(product, quantity));
                addItem = true;       
            }
        }
    }
}