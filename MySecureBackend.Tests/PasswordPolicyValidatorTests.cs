using MySecureBackend.WebApi.Services;

namespace MySecureBackend.Tests
{
    [TestClass]
    public sealed class PasswordPolicyValidatorTests
    {
        [TestMethod]
        public void Validate_PasswordTooShort_ReturnsInvalidResult()
        {
            var validator = new PasswordPolicyValidator();

            var result = validator.Validate("Test123!");

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors, "Password must be at least 10 characters long.");
        }

        [TestMethod]
        public void Validate_StrongPassword_ReturnsValidResult()
        {
            var validator = new PasswordPolicyValidator();

            var result = validator.Validate("Test1234!!");

            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0, result.Errors.Count);
        }
    }
}
