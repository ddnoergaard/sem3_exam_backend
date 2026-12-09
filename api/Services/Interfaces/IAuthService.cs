using api.Models;

namespace api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Admin> CheckLogin(string username, string password);
    }
}