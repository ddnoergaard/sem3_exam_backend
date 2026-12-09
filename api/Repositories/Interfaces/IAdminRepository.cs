using api.Models;

namespace api.Interfaces
{
    public interface IAdminRepository
    {
        Task<Admin?> CheckLogin(string username, string password);
        Task<Admin?> GetAdminByUsername(string username);
    }
}