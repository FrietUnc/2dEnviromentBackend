using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;

namespace MySecureBackend.WebApi.Services
{
    public class Environment2DCreationValidator
    {
        private readonly IEnvironment2DRepository _environmentRepository;

        public Environment2DCreationValidator(IEnvironment2DRepository environmentRepository)
        {
            _environmentRepository = environmentRepository;
        }

        public async Task<Environment2DCreationValidationResult> ValidateAsync(Environment2D environment, string ownerUserId)
        {
            var result = new Environment2DCreationValidationResult();
            var existingEnvironments = (await _environmentRepository.SelectAsync(ownerUserId)).ToList();

            if (string.IsNullOrWhiteSpace(environment.Name))
            {
                result.Errors.Add("Environment name is required.");
            }
            else
            {
                if (environment.Name.Length > 25)
                    result.Errors.Add("Environment name must be at most 25 characters long.");

                var duplicateNameExists = existingEnvironments.Any(x =>
                    string.Equals(x.Name, environment.Name, StringComparison.OrdinalIgnoreCase));

                if (duplicateNameExists)
                    result.Errors.Add("Environment name must be unique per user.");
            }

            if (environment.MaxLength < 20 || environment.MaxLength > 200)
                result.Errors.Add("Environment length must be between 20 and 200.");

            if (environment.MaxHeight < 10 || environment.MaxHeight > 100)
                result.Errors.Add("Environment height must be between 10 and 100.");

            if (existingEnvironments.Count >= 5)
                result.Errors.Add("A user can own at most 5 environments.");

            return result;
        }
    }
}
