using InventoryIntelligence.Application.Common.Behaviours;
using InventoryIntelligence.Application.Common.Interfaces;
using InventoryIntelligence.Application.TodoItems.Commands.CreateTodoItem;
using Mediator;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace InventoryIntelligence.Application.UnitTests.Common.Behaviours;

public class RequestLoggerTests
{
    private Mock<ILogger<CreateTodoItemCommand>> _logger = null!;
    private Mock<IUser> _user = null!;
    private Mock<IIdentityService> _identityService = null!;

    [SetUp]
    public void Setup()
    {
        _logger = new Mock<ILogger<CreateTodoItemCommand>>();
        _user = new Mock<IUser>();
        _identityService = new Mock<IIdentityService>();
    }

    [Test]
    public async Task ShouldCallGetUserNameAsyncOnceIfAuthenticated()
    {
        _user.Setup(x => x.Id).Returns(Guid.NewGuid().ToString());

        var requestLogger = new LoggingBehaviour<CreateTodoItemCommand, int>(_logger.Object, _user.Object, _identityService.Object);

        var request = new CreateTodoItemCommand { ListId = 1, Title = "title" };
        await requestLogger.Handle(request, CancellationToken.None, (r, ct) => ValueTask.FromResult(1));

        _identityService.Verify(i => i.GetUserNameAsync(It.IsAny<string>()), Times.Once);
    }

    [Test]
    public async Task ShouldNotCallGetUserNameAsyncOnceIfUnauthenticated()
    {
        var requestLogger = new LoggingBehaviour<CreateTodoItemCommand, int>(_logger.Object, _user.Object, _identityService.Object);

        var request = new CreateTodoItemCommand { ListId = 1, Title = "title" };
        await requestLogger.Handle(request, CancellationToken.None, (r, ct) => ValueTask.FromResult(1));

        _identityService.Verify(i => i.GetUserNameAsync(It.IsAny<string>()), Times.Never);
    }
}
