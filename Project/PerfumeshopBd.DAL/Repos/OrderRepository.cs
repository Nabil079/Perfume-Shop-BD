using PerfumeshopBd.DAL.Interfaces;
using Project.PerfumeshopBd.DAL.EF;
using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;

namespace PerfumeshopBd.DAL.Repos
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext db;

        public OrderRepository(ApplicationDbContext db)
        {
            this.db = db;
        }

        public bool Create(Order order)
        {
            db.Orders.Add(order);
            return db.SaveChanges() > 0;
        }

        public List<Order> Get()
        {
            return db.Orders.ToList();
        }

        public Order Get(int id)
        {
            return db.Orders.Find(id);
        }

        public bool Update(Order order)
        {
            var ex = Get(order.Id);
            db.Entry(ex).CurrentValues.SetValues(order);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var ex = Get(id);
            db.Orders.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public List<Order> GetByCustomer(int customerId)
        {
            return db.Orders
                .Where(o => o.CustomerId == customerId)
                .ToList();
        }

        public List<Order> GetByStatus(string status)
        {
            return db.Orders
                .Where(o => o.Status == status)
                .ToList();
        }

        public decimal GetTotalSales()
        {
            return db.Orders.Sum(o => o.TotalAmount);
        }
    }
}
