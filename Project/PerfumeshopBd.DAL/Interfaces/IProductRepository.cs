using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;
namespace Project.PerfumeshopBd.DAL.Interfaces
{
    public interface IProductRepository
    {
        bool Create(Product product);
        List<Product> Get();
        Product Get(int id);
        bool Update(Product product);
        bool Delete(int id);

        List<Product> SearchByName(string name);
        List<Product> GetBySeller(int sellerId);
        List<Product> GetByPriceRange(decimal min, decimal max);
    }
}
