namespace MySecureBackend.WebApi.Services
{
    public class PasswordPolicyValidator
    {
        public PasswordPolicyValidationResult Validate(string? password)
        {
            var result = new PasswordPolicyValidationResult();

            if (string.IsNullOrWhiteSpace(password))
            {
                result.Errors.Add("Password is required.");
                return result;
            }

            if (password.Length < 10)
                result.Errors.Add("Password must be at least 10 characters long.");

            if (!password.Any(char.IsLower))
                result.Errors.Add("Password must contain at least one lowercase character.");

            if (!password.Any(char.IsUpper))
                result.Errors.Add("Password must contain at least one uppercase character.");

            if (!password.Any(char.IsDigit))
                result.Errors.Add("Password must contain at least one digit.");

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                result.Errors.Add("Password must contain at least one special character.");

            return result;
        }
    }
}
