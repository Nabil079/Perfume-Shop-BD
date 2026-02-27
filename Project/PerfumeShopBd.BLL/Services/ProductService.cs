using PerfumeshopBd.BLL.DTOs;
using PerfumeshopBd.DAL.Interfaces;
using Project.PerfumeshopBd.BLL;
using Project.PerfumeshopBd.DAL;
using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;

namespace PerfumeshopBd.BLL.Services
{
    public class ProductService
    {
        private readonly IProductRepository repo;

        public ProductService(IProductRepository repo)
        {
            this.repo = repo;
        }

        public List<ProductDTO> Get()
        {
            var data = repo.Get();
            return MapperConfig.GetMapper().Map<List<ProductDTO>>(data);
        }

        public ProductDTO Get(int id)
        {
            var data = repo.Get(id);
            return MapperConfig.GetMapper().Map<ProductDTO>(data);
        }

        public bool Create(ProductDTO dto)
        {
            var data = MapperConfig.GetMapper().Map<Product>(dto);
            return repo.Create(data);
        }

        public bool Update(ProductDTO dto)
        {
            var data = MapperConfig.GetMapper().Map<Product>(dto);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }

      

        public List<ProductDTO> Search(string name)
        {
            var data = repo.SearchByName(name);
            return MapperConfig.GetMapper().Map<List<ProductDTO>>(data);
        }

        public List<ProductDTO> GetBySeller(int sellerId)
        {
            var data = repo.GetBySeller(sellerId);
            return MapperConfig.GetMapper().Map<List<ProductDTO>>(data);
        }

        public List<ProductDTO> GetByPriceRange(decimal min, decimal max)
        {
            var data = repo.GetByPriceRange(min, max);
            return MapperConfig.GetMapper().Map<List<ProductDTO>>(data);
        }
    }
}
