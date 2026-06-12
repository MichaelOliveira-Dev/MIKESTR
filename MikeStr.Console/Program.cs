using MikeStr.Console.Models;

List<Customer> customers = [];
List<Product> products = [];
List<Sale> sales = [];

bool running = true;

while (running)
{
    Console.Clear();
        Console.WriteLine(@"
------------------------------------------------------------    
------------------------------------------------------------
 ___    ___   _   _   __  _____   ______   _______   ______
|   \  /   | | | | | / / |  ___| |  ____| |__   __| |  __  |
| |\ \/ /| | | | | |/ /  | |__   | |____     | |    | |__| |
| | \  / | | | | |   /   |  __|  |____  |    | |    |    __|
| |  \/  | | | | |   \   | |          | |    | |    | |\ \
| |      | | | | | |\ \  | |___   ____| |    | |    | | \ \
|_|      |_| |_| |_| \_\ |_____| |______|    |_|    |_|  \_\

------------------------------------------------------------
------------------------------------------------------------");
    Console.WriteLine("1 - Cadastrar Usuário");
    Console.WriteLine("2 - Cadastrar Produto");
    Console.WriteLine("3 - Registrar Venda");
    Console.WriteLine("4 - Listar Usuários");
    Console.WriteLine("5 - Listar Produtos");
    Console.WriteLine("6 - Listar Vendas");
    Console.WriteLine("0 - Sair");

    string? selectedOption = Console.ReadLine();
    bool isValid = true;
    switch (selectedOption)
    {
        case "1":
            do
            {
                Console.WriteLine("-- Cadastrar usuário --");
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
                        Console.WriteLine("Email: ");
                        var email = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(email))
                        {
                            Console.WriteLine("Email não foi preenchido!");
                            isValid = false;                         
                        } else if (!string.IsNullOrWhiteSpace(email))
                        {                        
                            customers.Add(new Customer(name, email));
                            Console.WriteLine("Usuário cadastrado com sucesso!");
                            isValid = true;
                        }
                    } while (!isValid) ;
                }             
            } while (!isValid);
        break;

        case "2":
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
                                    products.Add(new Product(name, price));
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
            break;

        case "3":
            do
            {                
                Console.WriteLine("-- Registrar venda --");
                Console.WriteLine("---------------------");
                Console.WriteLine("-- Selecione o cliente --");
                int index = 1;
                foreach(Customer customer in customers)
                {
                    Console.WriteLine($"{index} | Nome: {customer.Name} | Email: {customer.Email}");
                    index++;
                }
                selectedOption = Console.ReadLine();
                if (!int.TryParse(selectedOption, out int customerIndex))
                {
                    Console.WriteLine("Você não digitou um número.");
                    isValid = false;
                } else if (customerIndex <= 0 || customerIndex > customers.Count())
                {
                    Console.WriteLine("Você não digitou um número válido.");
                    isValid = false;                    
                }
                else
                {
                    index = 1;
                    foreach(Customer customer in customers)
                    {
                        if (index == customerIndex)
                        {
                            Sale sale = new Sale(customer);
                            bool moreProducts = true;
                            do
                            {
                                Console.WriteLine("-- Selecione o produto --");
                                index = 1;
                                foreach(Product product in products)
                                {
                                    Console.WriteLine($"{index} | Nome: {product.Name} | Preço: {product.Price} | Estoque disponível: {product.Stock}");
                                    index++;                                
                                }
                                
                                selectedOption = Console.ReadLine();
                                if (!int.TryParse(selectedOption, out int productIndex))
                                {
                                    Console.WriteLine("Você não digitou um número.");
                                    isValid = false;
                                } else if (productIndex <= 0 || productIndex > products.Count())
                                {
                                    Console.WriteLine("Você não digitou um número válido.");
                                    isValid = false;                    
                                }
                                else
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
                                        index = 1;
                                        foreach(Product product in products)
                                        {
                                            if(productIndex == index)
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

                                                if(addItem)
                                                    sale.AddItem(new SaleItem(product, quantity));

                                                         
                                                isValid = true;
                                            }
                                            index++;
                                        }
                                    }

                                }
                                do
                                {
                                    Console.WriteLine("Você quer adicionar mais algum produto?");
                                    Console.WriteLine("1 - Sim");                                
                                    Console.WriteLine("2 - Não");
                                    selectedOption = Console.ReadLine();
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
                                            isValid = false;
                                            break;
                                    }
                                    
                                } while (!isValid);
                                                    
                            }while(moreProducts);
                            try
                            {
                                sale.Finalize();
                                sales.Add(sale);
                                Console.WriteLine("A compra foi bem sucedida!");
                                isValid = true;                            
                            } catch(Exception ex)
                            {
                                Console.WriteLine("Algo deu errado:");
                                Console.WriteLine(ex.Message);
                                sale.Cancel();
                                sales.Add(sale);
                                Console.WriteLine("A compra foi cancelada!");
                                Console.WriteLine("-----------------------");
                                Console.WriteLine("Aperte ENTER para voltar ao menu.");
                                Console.ReadLine(); 

                                isValid = true;                               
                            }
                            break;
                        } else
                        {  
                            index++;
                        }
                    }

                }
                
            } while (!isValid);
            break;

        case "4":
            Console.WriteLine("-- Listar Usuários --");
            Console.WriteLine("---------------------");
            foreach (Customer customer in customers)
            {
                Console.WriteLine($"Nome: {customer.Name}");
                Console.WriteLine($"Email: {customer.Email}");
                Console.WriteLine($"-----------------------");
            }
            Console.WriteLine("0 - Voltar");
            selectedOption = Console.ReadLine();
            break;

        case "5":
            Console.WriteLine("-- Listar Produtos --");
            Console.WriteLine("---------------------");
            foreach (Product product in products)
            {
                Console.WriteLine($"Nome: {product.Name}");
                Console.WriteLine($"Preço: {product.Price}");
                Console.WriteLine($"-----------------------");
            }
            Console.WriteLine("Aperte ENTER para retornar ao menu.");
            Console.ReadLine();
            break;

        case "6":
            Console.WriteLine("-- Listar vendas --");
            Console.WriteLine("---------------------");
            foreach (Sale sale in sales)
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
            selectedOption = Console.ReadLine();
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}