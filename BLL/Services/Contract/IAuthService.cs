namespace BLL.Services.Contract
{
    public interface IAuthService
    {
        Task<ApplicationUser> RegisterAsync(string name, string email, string password);
        Task<ApplicationUser> LoginAsync(string email, string password);
        bool VerifyPassword(string password, string passwordHash);
    }
}
