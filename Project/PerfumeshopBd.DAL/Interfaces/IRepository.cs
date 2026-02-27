using System.Collections.Generic;
using System.Threading.Tasks;
using Project.PerfumeshopBd.DAL.Interfaces;
using Project.PerfumeshopBd.DAL.EF.Models;
namespace PerfumeshopBd.DAL.Interfaces
{
    public interface IRepository<T> where T : class
    {
        bool Create(T entity);
        List<T> Get();
        T Get(int id);
        bool Update(T entity);
        bool Delete(int id);
    }
}
