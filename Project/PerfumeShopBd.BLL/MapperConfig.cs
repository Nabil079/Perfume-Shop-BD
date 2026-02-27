using AutoMapper;
using PerfumeshopBd.BLL.DTOs;
using Project.PerfumeshopBd.DAL.EF.Models;

namespace Project.PerfumeshopBd.BLL
{
    public class MapperConfig
    {
        private static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Product, ProductDTO>().ReverseMap();
            cfg.CreateMap<User, UserDTO>().ReverseMap();
            cfg.CreateMap<Order, OrderDTO>().ReverseMap();
        });

        public static IMapper GetMapper()
        {
            return config.CreateMapper();
        }
    }
}
