using Ardalis.Result;
using FluentAssertions;
using NSubstitute;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Features.Notifications.Commands.MarkNotificationsAsRead;
using Prisma.Domain.Aggregates.NotificationAggregate;
using Prisma.Domain.Interfaces;

namespace Prisma.Application.Tests.Features.Notifications.Commands.MarkNotificationsAsRead;

public class MarkNotificationAsReadCommandHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUserService _currentUserService =
        Substitute.For<ICurrentUserService>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly IRepository<Notification, Guid> _repository = Substitute.For<
        IRepository<Notification, Guid>
    >();

    private readonly Guid _currentUserId = Guid.NewGuid();
    private readonly MarkNotificationsAsReadCommandHandler _handler;

    public MarkNotificationAsReadCommandHandlerTests()
    {
        _unitOfWork.GetOrCreateRepository<Notification, Guid>().Returns(_repository);
        _currentUserService.IsAuthenticated.Returns(true);
        _currentUserService.UserId.Returns(_currentUserId);
        _timeProvider.GetUtcNow().Returns(Now);

        _handler = new MarkNotificationsAsReadCommandHandler(
            _unitOfWork,
            _currentUserService,
            _timeProvider
        );
    }

    private void SetupNotification(Notification? notification) =>
        _repository
            .GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(notification);

    [Fact]
    public async Task Handle_WhenNotificationIsMissing_ReturnsNotFound()
    {
        SetupNotification(null);

        var result = await _handler.Handle(
            new MarkNotificationAsReadCommand(Guid.NewGuid()),
            CancellationToken.None
        );

        result.Status.Should().Be(ResultStatus.NotFound);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenNotificationBelongsToAnotherUser_ReturnsNotFoundWithoutSaving()
    {
        var notification = Notification.Create(
            Guid.NewGuid(),
            NotificationType.Announcement,
            "Title",
            "Message"
        );
        SetupNotification(notification);

        var result = await _handler.Handle(
            new MarkNotificationAsReadCommand(notification.Id),
            CancellationToken.None
        );

        result.Status.Should().Be(ResultStatus.NotFound);
        notification.ReadAt.Should().BeNull();
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WhenNotificationBelongsToCurrentUser_StampsReadAndSaves()
    {
        var notification = Notification.Create(
            _currentUserId,
            NotificationType.Announcement,
            "Title",
            "Message"
        );
        SetupNotification(notification);

        var result = await _handler.Handle(
            new MarkNotificationAsReadCommand(notification.Id),
            CancellationToken.None
        );

        result.IsSuccess.Should().BeTrue();
        notification.ReadAt.Should().Be(Now);
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
