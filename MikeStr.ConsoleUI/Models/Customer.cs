namespace MikeStr.ConsoleUI.Models
{
    public class Customer
    {
        public Customer(
            string name,
            string email
        )
        {
            Name = name;
            Email = email;
        }
        public int CodCustomer {get; set;}
        public string Name {get; set;}
        public string Email {get; set;}
    }
}