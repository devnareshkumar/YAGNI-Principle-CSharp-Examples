using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace YAGNIExamples.Authentication.WithYAGNI
{
    // Simple solution for current username/password requirement
    public class AuthenticationService
    {
        private readonly IUserRepository _userRepository;

        public AuthenticationService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<LoginResult> LoginAsync(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return new LoginResult 
                { 
                    Success = false, 
                    ErrorMessage = "Username and password are required" 
                };
            }

            var user = await _userRepository.GetByUsernameAsync(username);

            if (user == null)
            {
                return new LoginResult 
                { 
                    Success = false, 
                    ErrorMessage = "Invalid credentials" 
                };
            }

            var passwordHash = HashPassword(password, user.Salt);

            if (passwordHash != user.PasswordHash)
            {
                return new LoginResult 
                { 
                    Success = false, 
                    ErrorMessage = "Invalid credentials" 
                };
            }

            var sessionToken = GenerateSessionToken(user.Id);

            return new LoginResult 
            { 
                Success = true, 
                UserId = user.Id,
                SessionToken = sessionToken
            };
        }

        private string HashPassword(string password, string salt)
        {
            using (var sha256 = SHA256.Create())
            {
                var saltedPassword = password + salt;
                var bytes = Encoding.UTF8.GetBytes(saltedPassword);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        private string GenerateSessionToken(int userId)
        {
            var tokenData = $"{userId}:{DateTime.UtcNow.Ticks}:{Guid.NewGuid()}";
            var bytes = Encoding.UTF8.GetBytes(tokenData);
            return Convert.ToBase64String(bytes);
        }
    }

    public class LoginResult
    {
        public bool Success { get; set; }
        public int UserId { get; set; }
        public string SessionToken { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
    }

    public interface IUserRepository
    {
        Task<User> GetByUsernameAsync(string username);
    }
}
