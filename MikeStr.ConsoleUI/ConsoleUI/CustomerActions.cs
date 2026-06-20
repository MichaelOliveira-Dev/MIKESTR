using MikeStr.ConsoleUI.Models;

namespace MikeStr.ConsoleUI
{
    public class CustomerActions
    {
        public void RegisterCustomer(Company company)
        {
            bool isValid = true;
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
                            company.Customers.Add(new Customer(name, email));
                            Console.WriteLine("Usuário cadastrado com sucesso!");
                            isValid = true;
                        }
                    } while (!isValid) ;
                }             
            } while (!isValid);
            
        }
        public void ListCustomers(Company company)
        {
            Console.WriteLine("-- Listar Usuários --");
            Console.WriteLine("---------------------");
            foreach (Customer customer in company.Customers)
            {
                Console.WriteLine($"Nome: {customer.Name}");
                Console.WriteLine($"Email: {customer.Email}");
                Console.WriteLine($"-----------------------");
            }
            Console.WriteLine("0 - Voltar");
            Console.ReadLine();
        }
    }
}