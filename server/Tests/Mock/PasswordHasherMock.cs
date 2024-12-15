using Microsoft.AspNetCore.Identity;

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

    public static Mock<IPasswordHasher<TEntity>> CreateWithPasswordDictionary(
        IDictionary<string, string> passwordHashPairs)
    {
        var mock = new Mock<IPasswordHasher<TEntity>>();

        mock.Setup(ph =>
                       ph.HashPassword(It.IsAny<TEntity>(), It.IsAny<string>()))
            .Returns(
                (TEntity _, string password) =>
                    passwordHashPairs.TryGetValue(password, out var hash)
                        ? hash
                        : throw new InvalidOperationException(
                              $"Password '{password}' not found in hash dictionary."));

        mock.Setup(ph => ph.VerifyHashedPassword(It.IsAny<TEntity>(),
                                                 It.IsAny<string>(),
                                                 It.IsAny<string>()))
            .Returns((TEntity _, string hash, string password) =>
                         passwordHashPairs.TryGetValue(password,
                                                       out var expectedHash) &&
                                 expectedHash == hash
                             ? PasswordVerificationResult.Success
                             : PasswordVerificationResult.Failed);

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
