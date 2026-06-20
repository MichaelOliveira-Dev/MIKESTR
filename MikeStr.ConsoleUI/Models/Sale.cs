using MikeStr.ConsoleUI.Enum;

namespace MikeStr.ConsoleUI.Models
{
    public class Sale
    {        
        public Sale(
            Customer customer
        )
        {
            if(customer is null)
                throw new Exception();
                
            Customer = customer;
            SaleDate = DateTime.Now;
            Status = SaleStatus.Draft;
        }
        
        public int CodSale { get; private set; }
        public Customer Customer { get; private set; }
        public DateTime SaleDate { get;}
        public List<SaleItem> Items { get; private set; } = [];
        public SaleStatus Status { get; private set;}
        public decimal TotalValue => Items
            .Where(item => item.Status == SaleItemStatus.Active)
            .Sum(item => item.TotalValue);
        public void AddItem(SaleItem item)
        {
            if(item is null)
                throw new Exception("Item está nulo.");

            if(Status != SaleStatus.Draft)
                throw new Exception("Esta compra já foi finalizada ou cancelada.");

            Items.Add(item);
        }
        public void CancelItem(SaleItem item)
        {
            if(item is null)
                throw new Exception("Item está nulo.");

            if(Status != SaleStatus.Draft)
                throw new Exception("Esta compra já foi finalizada ou cancelada.");
            
            if(!Items.Contains(item))
                throw new Exception("Não há item para ser cancelado.");

            item.CancelItem();            
        }
        public void Finalize()
        {
            if(Status != SaleStatus.Draft)
                throw new Exception("Esta compra já foi finalizada ou cancelada.");

            if(!Items.Any(i => i.Status == SaleItemStatus.Active))
                throw new Exception("Não há itens ativos para compra.");

            foreach(SaleItem item in Items)
            {
                if(item.Status == SaleItemStatus.Active)
                {
                    if(item.Quantity > item.Product.Stock)
                        throw new Exception($"Estoque insulficiente para o item: {item.Product.Name}.");

                    item.Product.RemoveStock(item.Quantity);
                }
            }

            Status = SaleStatus.Finalized;
        }
        public void Cancel()
        {
            if(Status != SaleStatus.Draft)
                throw new Exception("Esta compra já foi finalizada ou cancelada.");

            Status = SaleStatus.Cancelled;
        }
    }
}