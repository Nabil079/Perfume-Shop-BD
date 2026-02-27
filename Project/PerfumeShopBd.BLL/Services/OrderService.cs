using PerfumeshopBd.BLL.DTOs;
using PerfumeshopBd.DAL.Interfaces;
using Project.PerfumeshopBd.BLL;
using Project.PerfumeshopBd.DAL;
using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;
using Project.PerfumeshopBd.DAL.Repos;

namespace PerfumeshopBd.BLL.Services
{
    public class OrderService
    {
        private readonly IOrderRepository repo;
        public OrderService(IOrderRepository repo)
        {
            this.repo = repo;
        }

        public List<OrderDTO> Get()
        {
            var data = repo.Get();
            var mapper = MapperConfig.GetMapper();
            return mapper.Map<List<OrderDTO>>(data);
        }

        public OrderDTO Get(int id)
        {
            return MapperConfig.GetMapper().Map<OrderDTO>(repo.Get(id));
        }

        public bool Create(OrderDTO c)
        {
            var mapper = MapperConfig.GetMapper();
            var data = mapper.Map<Order>(c);
            return repo.Create(data);
        }

        public bool Update(OrderDTO c)
        {
            var mapper = MapperConfig.GetMapper();
            var data = mapper.Map<Order>(c);
            return repo.Update(data);
        }

        public bool Delete(int id)
        {
            return repo.Delete(id);
        }
    }
}
