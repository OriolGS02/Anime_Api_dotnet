using MiPrimeraAPI.Data;
using MiPrimeraAPI.Interfaces;
using MiPrimeraAPI.Models;
using System.Xml.Linq;
using static Azure.Core.HttpHeader;

namespace MiPrimeraAPI.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DataContext _context;

        public UserRepository(DataContext context)
        {
            _context = context;
        }

        public ICollection<User> GetUsers()
        {
            return _context.Users.OrderBy(u => u.Id).ToList();
        }

        public User GetUser(int id)
        {
            return _context.Users.Where(u => u.Id == id).FirstOrDefault();
        }

        public User GetUser(string email)
        {
            return _context.Users.Where(u => u.Email == email).FirstOrDefault();
        }

        public bool UserExist(int userid)
        {
            return _context.Users.Any(u => u.Id == userid);
        }

        public bool UserExist(string userEmail)
        {
            return _context.Users.Any(u => u.Email == userEmail);
        }

        public bool Save()
        {
            var saved = _context.SaveChanges();//generate SQL and send it to database as querry 
            return saved > 0 ? true : false;
        }
        public bool CreateUser(User user)
        {
            _context.Add(user);

            return Save();
        }

        public bool UpdateUser(User user,int reviewerid)
        {
            _context.Update(user);

            return Save();
        }
        public bool DeleteUser(User user)
        {
            _context.Remove(user);

            return Save();
        }

        public bool CreateUserForExistingReviewer(User user,int reviewerId)
        {
            _context.Add(user);

            return Save();
        }
    }
}
