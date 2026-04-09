using Moq;
using MySecureBackend.WebApi.Models;
using MySecureBackend.WebApi.Repositories;
using MySecureBackend.WebApi.Services;

namespace MySecureBackend.Tests
{
    [TestClass]
    public sealed class Environment2DCreationValidatorTests
    {
        private Mock<IEnvironment2DRepository> environmentRepository = null!;
        private Environment2DCreationValidator validator = null!;

        [TestInitialize]
        public void Setup()
        {
            environmentRepository = new Mock<IEnvironment2DRepository>();
            validator = new Environment2DCreationValidator(environmentRepository.Object);
        }

        [TestMethod]
        public async Task ValidateAsync_DuplicateWorldNameForSameUser_ReturnsInvalidResult()
        {
            var ownerUserId = "user-1";
            var environment = new Environment2D
            {
                Name = "Mijn Wereld",
                MaxLength = 50,
                MaxHeight = 30
            };

            environmentRepository
                .Setup(x => x.SelectAsync(ownerUserId))
                .ReturnsAsync(new[]
                {
                    new Environment2D
                    {
                        Id = Guid.NewGuid(),
                        Name = "Mijn Wereld",
                        OwnerUserId = ownerUserId,
                        MaxLength = 60,
                        MaxHeight = 40
                    }
                });

            var result = await validator.ValidateAsync(environment, ownerUserId);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors, "Environment name must be unique per user.");
        }

        [TestMethod]
        public async Task ValidateAsync_UserAlreadyHasFiveWorlds_ReturnsInvalidResult()
        {
            var ownerUserId = "user-1";
            var environment = new Environment2D
            {
                Name = "Nieuwe Wereld",
                MaxLength = 50,
                MaxHeight = 30
            };

            environmentRepository
                .Setup(x => x.SelectAsync(ownerUserId))
                .ReturnsAsync(Enumerable.Range(1, 5).Select(index => new Environment2D
                {
                    Id = Guid.NewGuid(),
                    Name = $"Wereld {index}",
                    OwnerUserId = ownerUserId,
                    MaxLength = 50,
                    MaxHeight = 30
                }));

            var result = await validator.ValidateAsync(environment, ownerUserId);

            Assert.IsFalse(result.IsValid);
            CollectionAssert.Contains(result.Errors, "A user can own at most 5 environments.");
        }
    }
}
