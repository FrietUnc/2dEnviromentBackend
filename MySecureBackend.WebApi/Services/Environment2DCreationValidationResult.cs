namespace MySecureBackend.WebApi.Services
{
    public class Environment2DCreationValidationResult
    {
        public bool IsValid => Errors.Count == 0;
        public List<string> Errors { get; } = new();
    }
}
