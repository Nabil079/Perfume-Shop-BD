using PerfumeshopBd.BLL.DTOs;
using Project.PerfumeshopBd.BLL;
using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;



namespace PerfumeshopBd.BLL.Services
{
    public class UserService
    {
        private readonly IUserRepository repo;

        public UserService(IUserRepository repo)
        {
            this.repo = repo;
        }

        public List<UserDTO> Get()
        {
            var data = repo.GetAll();
            var mapper = MapperConfig.GetMapper();
            return mapper.Map<List<UserDTO>>(data);
        }

        public UserDTO Get(int id)
        {
            return MapperConfig.GetMapper().Map<UserDTO>(repo.GetById(id));
        }

        public bool Create(UserDTO c)
        {
            var mapper = MapperConfig.GetMapper();
            var data = mapper.Map<User>(c);
            repo.Add(data);
            return true;
        }

        public bool Update(UserDTO c)
        {
            var mapper = MapperConfig.GetMapper();
            var data = mapper.Map<User>(c);
            repo.Update(data);
            return true;
        }

        public bool Delete(int id)
        {
            repo.Delete(id);
            return true;
        }
    }
}