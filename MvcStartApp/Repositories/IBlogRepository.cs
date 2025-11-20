using MvcStartApp.Models.Db;
using System.Threading.Tasks;

namespace MvcStartApp.Repositories
{
    public interface IBlogRepository
    {
        Task AddUser(User user);
        Task<User[]> GetUsers();
        // >>> Новый метод для регистрации
        Task<User> RegisterUser(User user);

    }
}
