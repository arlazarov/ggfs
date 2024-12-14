using Moq;
using Shared.Interfaces;

namespace Tests.Mocks;

public static class DbValidatorMock
{
    public static Mock<IDbValidator> Create(bool emailExists = false)
    {
        var mock = new Mock<IDbValidator>();

        mock.Setup(db => db.IsEmailExists(It.IsAny<string>(), It.IsAny<int>(),
                                          CancellationToken.None))
            .ReturnsAsync(emailExists);

        return mock;
    }
}
