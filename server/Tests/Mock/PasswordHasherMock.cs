using Microsoft.AspNetCore.Identity;
using Moq;

namespace Tests.Mocks;

public static class PasswordHasherMock<TEntity>
    where TEntity : class
{
    public static Mock<IPasswordHasher<TEntity>> Create(string password,
                                                        string hashedPassword)
    {
        var mock = new Mock<IPasswordHasher<TEntity>>();

        mock.Setup(ph => ph.HashPassword(It.IsAny<TEntity>(), password))
            .Returns(hashedPassword);

        mock.Setup(ph => ph.VerifyHashedPassword(It.IsAny<TEntity>(),
                                                 hashedPassword, password))
            .Returns(PasswordVerificationResult.Success);

        mock.Setup(ph => ph.VerifyHashedPassword(It.IsAny<TEntity>(),
                                                 It.IsAny<string>(),
                                                 It.IsAny<string>()))
            .Returns(PasswordVerificationResult.Failed);

        return mock;
    }

    public static Mock<IPasswordHasher<TEntity>> CreateWithCustomSetup(
        Action<Mock<IPasswordHasher<TEntity>>> setupAction)
    {
        var mock = new Mock<IPasswordHasher<TEntity>>();
        setupAction(mock);
        return mock;
    }
}
