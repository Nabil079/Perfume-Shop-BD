using Project.PerfumeshopBd.DAL.EF;
using Project.PerfumeshopBd.DAL.EF.Models;
using Project.PerfumeshopBd.DAL.Interfaces;

namespace Project.PerfumeshopBd.DAL.Repos
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext db;

        public UserRepository(ApplicationDbContext db)
        {
            this.db = db;
        }

        public void Add(User user)
        {
            db.Users.Add(user);
            db.SaveChanges();
        }

        public List<User> GetAll()
        {
            return db.Users.ToList();
        }

        public User GetById(int id)
        {
            return db.Users.Find(id);
        }

        public User GetByEmail(string email)
        {
            return db.Users.FirstOrDefault(u => u.Email == email);
        }

        public void Update(User user)
        {
            var ex = GetById(user.Id);
            db.Entry(ex).CurrentValues.SetValues(user);
            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var ex = GetById(id);
            db.Users.Remove(ex);
            db.SaveChanges();
        }
    }
}
