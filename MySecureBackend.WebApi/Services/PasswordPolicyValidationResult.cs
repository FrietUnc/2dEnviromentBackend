namespace MySecureBackend.WebApi.Services
{
    public class PasswordPolicyValidationResult
    {
        public bool IsValid => Errors.Count == 0;
        public List<string> Errors { get; } = new();
    }
}
