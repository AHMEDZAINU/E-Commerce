using DAL.Repositories.Contract;

namespace BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AuthService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApplicationUser> RegisterAsync(string name, string email, string password)
        {
            // ✅ Business Rule: تأكد إن الإيميل مش موجود قبل كده
            var allUsers = await _unitOfWork.Users.GetAllAsync();
            var existingUser = allUsers.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
                throw new Exception("الإيميل ده مسجل قبل كده");

            var user = new ApplicationUser
            {
                Name = name,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = "Customer"
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveAsync();

            return user;
        }

        public async Task<ApplicationUser> LoginAsync(string email, string password)
        {
            var allUsers = await _unitOfWork.Users.GetAllAsync();
            var user = allUsers.FirstOrDefault(u => u.Email == email);

            if (user == null)
                throw new Exception("الإيميل أو كلمة المرور غلط");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                throw new Exception("الإيميل أو كلمة المرور غلط");

            return user;
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }

    }
}
