using System.Threading.Tasks;

namespace YAGNIExamples.Authentication.WithoutYAGNI
{
    // Anticipating multiple authentication providers we don't use
    public interface IAuthenticationProvider
    {
        Task<AuthResult> AuthenticateAsync(ICredentials credentials);
        Task<bool> ValidateTokenAsync(string token);
        Task<string> RefreshTokenAsync(string refreshToken);
        Task RevokeTokenAsync(string token);
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public int UserId { get; set; }
        public string ErrorMessage { get; set; }
    }
}
