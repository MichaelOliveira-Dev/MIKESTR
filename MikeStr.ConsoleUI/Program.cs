using MikeStr.ConsoleUI;
using MikeStr.ConsoleUI.Models;

var customers = new CustomerActions();
var products = new ProductActions();
var sales = new SaleActions();

Company company = new Company();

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
            customers.RegisterCustomer(company);
        break;

        case "2":
            products.RegisterProduct(company);
            break;

        case "3":
            sales.RegisterSale(company);
            break;

        case "4":
            customers.ListCustomers(company);
            break;

        case "5":
            products.ListProducts(company);
            break;

        case "6":
            sales.ListSales(company);
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Opção inválida");
            break;
    }
}