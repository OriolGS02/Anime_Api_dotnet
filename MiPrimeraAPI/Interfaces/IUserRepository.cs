using MiPrimeraAPI.Dto;
using MiPrimeraAPI.Models;

namespace MiPrimeraAPI.Interfaces
{
    public interface IUserRepository
    {
        ICollection<User> GetUsers();

        User GetUser(int id);
        User GetUser(string email);
        bool UserExist(int userid);
        bool UserExist(string useremail);
        bool CreateUser(User user);
        bool UpdateUser(User user, int reviewer);
        bool DeleteUser(User user);  
        bool CreateUserForExistingReviewer(User user,int reviewerId);
        bool Save();
    }
}
