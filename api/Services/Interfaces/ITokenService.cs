namespace api.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateJwtToken(string username);
    }
}