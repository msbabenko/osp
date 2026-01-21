using Osp.Models;

namespace Osp.Repositories
{
    public interface IUserRepo
    {
        Task<User> AddUserAsync(User user);
        Task<User?> GetUserByIdAsync(Guid id);
        Task<bool> EmailExistsAsync(string email);

        Task<User?> GetUserByEmailAsync(string email);
        Task UpdateAsync(User user);
        Task DeleteAsync(User user);
    }
}
