using Project.PerfumeshopBd.DAL.EF;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace Project.PerfumeshopBd.DAL.Repos
{
    public class Repository<T> where T : class
    {
        protected ApplicationDbContext db;

        public Repository(ApplicationDbContext db)
        {
            this.db = db;
        }

        public List<T> Get()
        {
            return db.Set<T>().ToList();
        }

        public T Get(int id)
        {
            return db.Set<T>().Find(id);
        }

        public bool Create(T obj)
        {
            db.Set<T>().Add(obj);
            return db.SaveChanges() > 0;
        }

        public bool Update(T obj)
        {
            db.Set<T>().Update(obj);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var data = db.Set<T>().Find(id);
            if (data == null) return false;
            db.Set<T>().Remove(data);
            return db.SaveChanges() > 0;
        }
    }
}
