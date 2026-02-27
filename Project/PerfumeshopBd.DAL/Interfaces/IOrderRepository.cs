using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;
namespace Project.PerfumeshopBd.DAL.Interfaces
{
    public interface IOrderRepository
    {
        bool Create(Order order);
        List<Order> Get();
        Order Get(int id);
        bool Update(Order order);
        bool Delete(int id);

        List<Order> GetByCustomer(int customerId);
        List<Order> GetByStatus(string status);
        decimal GetTotalSales();
    }
}
