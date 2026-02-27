using PerfumeshopBd.DAL.Interfaces;
using Project.PerfumeshopBd.DAL.EF;
using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;

namespace PerfumeshopBd.DAL.Repos
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext db;

        public ProductRepository(ApplicationDbContext db)
        {
            this.db = db;
        }

        public bool Create(Product product)
        {
            db.Products.Add(product);
            return db.SaveChanges() > 0;
        }

        public List<Product> Get()
        {
            return db.Products.ToList();
        }

        public Product Get(int id)
        {
            return db.Products.Find(id);
        }

        public bool Update(Product product)
        {
            var ex = Get(product.Id);
            db.Entry(ex).CurrentValues.SetValues(product);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var ex = Get(id);
            db.Products.Remove(ex);
            return db.SaveChanges() > 0;
        }

        public List<Product> SearchByName(string name)
        {
            return db.Products
                .Where(p => p.Name.Contains(name))
                .ToList();
        }

        public List<Product> GetBySeller(int sellerId)
        {
            return db.Products
                .Where(p => p.SellerId == sellerId)
                .ToList();
        }

        public List<Product> GetByPriceRange(decimal min, decimal max)
        {
            return db.Products
                .Where(p => p.Price >= min && p.Price <= max)
                .ToList();
        }
    }
}
