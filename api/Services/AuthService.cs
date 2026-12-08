using api.Interfaces;
using api.Models;
using api.Services.Interfaces;

namespace api.Services
{
    public class AuthService : IAuthService
    {
        private IAdminRepository _adminRepo;

        public AuthService(IAdminRepository adminRepository)
        {
            _adminRepo = adminRepository;
        }

        //Hvis vi får implementeret admin login i frontend, skal hashing af passwordogså lige laves hertil.
        public async Task<Admin> CheckLogin(string username, string password)
        {
            Admin? admin = await _adminRepo.GetAdminByUsername(username);

            if (admin is null) throw new ArgumentException("Admin not found");

            if (admin.UserName == username && admin.Password == password) return admin;

            throw new ArgumentException("Username or password incorrect");
        }

    }
}
