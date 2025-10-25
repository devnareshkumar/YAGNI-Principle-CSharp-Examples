namespace YAGNIExamples.Authentication.WithoutYAGNI
{
    // Multiple credential types we don't currently support
    public interface ICredentials { }

    public class UsernamePasswordCredentials : ICredentials
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class OAuth2Credentials : ICredentials
    {
        public string Provider { get; set; }
        public string AccessToken { get; set; }
    }

    public class BiometricCredentials : ICredentials
    {
        public byte[] BiometricData { get; set; }
    }
}
