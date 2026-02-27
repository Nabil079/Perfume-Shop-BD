using PerfumeshopBd.DAL.Repos;
using Project.PerfumeshopBd.DAL.EF;
using Project.PerfumeshopBd.DAL.Interfaces;
using Project.PerfumeshopBd.DAL.Repos;
namespace Project.PerfumeshopBd.DAL
{
    public class DataAccessFactory
    {
        private readonly ApplicationDbContext _db;

        public DataAccessFactory(ApplicationDbContext db)
        {
            _db = db;
        }

        public IUserRepository UserData()
        {
            return (IUserRepository)new UserRepository(_db);
        }

        public IProductRepository ProductData()
        {
            return (IProductRepository)new ProductRepository(_db);
        }

        public IOrderRepository OrderData()
        {
            return (IOrderRepository) new OrderRepository(_db);
        }
    }
}
