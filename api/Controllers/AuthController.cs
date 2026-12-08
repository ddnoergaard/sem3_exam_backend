using api.Interfaces;
using api.Models;                 // NY
using api.Models.DTO;
using api.Repositories;           // NY
using api.Services;
using api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;

        public AuthController(IConfiguration config, ITokenService tokenService, IAuthService authService)   // NY: AdminRepository tilføjet
        {
            _config = config;
            _tokenService = tokenService;
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest login)
        {
            // GAMMEL: hardcodet login - erstattet af AdminRepository herunder
            //if (login.Username == "admin" && login.Password == "1234")
            //{
            //    var token = GenerateJwtToken(login.Username);
            //    return Ok(new { token });
            //}
            //
            //return Unauthorized("Invalid username or password.");

            // NY: spørg AdminRepository om brugernavn og kodeord passer

            Admin admin = new();
            try
            {
                admin = await _authService.CheckLogin(login.Username, login.Password);
            }
            catch (ArgumentException)
            {
                return Unauthorized("Invalid username or password");
            }

            var token = _tokenService.GenerateJwtToken(admin.UserName);
            return Ok(new { token });
        }
    }
}