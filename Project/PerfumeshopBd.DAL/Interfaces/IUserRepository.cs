using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;
namespace Project.PerfumeshopBd.DAL.Interfaces
{
    public interface IUserRepository
    {
        void Add(User user);
        List<User> GetAll();
        User GetById(int id);
        void Update(User user);
        void Delete(int id);

        User GetByEmail(string email);
    }
}
