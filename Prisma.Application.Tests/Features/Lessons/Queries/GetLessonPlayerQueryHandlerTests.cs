using Ardalis.Result;
using FluentAssertions;
using NSubstitute;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Application.Abstractions.Persistence;
using Prisma.Application.Abstractions.Services;
using Prisma.Application.Abstractions.VideoServices;
using Prisma.Application.Features.Lessons.Queries.GetLessonPlayer;
using Prisma.Application.Tests.TestSupport;
using Prisma.Domain.Aggregates.VideoLibraryAggregate;
using Prisma.Domain.Entities.EnrollmentAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Enums;
using Prisma.Domain.ValueObjects.ContentDomain;
using Prisma.Domain.ValueObjects.UserDomain;

namespace Prisma.Application.Tests.Features.Lessons.Queries;

public class GetLessonPlayerQueryHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 7, 10, 0, 0, TimeSpan.Zero);
    private const string CdnHostname = "cdn.example.com";
    private const string ZoneSecurityKey = "zone-security-key";

    private readonly IReadonlyAppDbContext _dbContext = Substitute.For<IReadonlyAppDbContext>();

    private readonly ICurrentUserService _currentUserService =
        Substitute.For<ICurrentUserService>();

    private readonly IVideoStreamServices _videoStreamServices =
        Substitute.For<IVideoStreamServices>();

    private readonly IVideoStorageService _videoStorageService =
        Substitute.For<IVideoStorageService>();

    private readonly IStorageService _storageService = Substitute.For<IStorageService>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();

    private readonly List<Lesson> _lessons = [];
    private readonly List<VideoLibrary> _libraries = [];

    private readonly GetLessonPlayerQueryHandler _sut;

    public GetLessonPlayerQueryHandlerTests()
    {
        _dbContext.Entity<Lesson, int>().Returns(_ => _lessons.AsAsyncQueryable());
        _dbContext.Entity<VideoLibrary, int>().Returns(_ => _libraries.AsAsyncQueryable());
        _timeProvider.GetUtcNow().Returns(Now);

        _sut = new GetLessonPlayerQueryHandler(
            _dbContext,
            _currentUserService,
            _videoStreamServices,
            _videoStorageService,
            _storageService,
            _timeProvider
        );
    }

    [Fact]
    public async Task Handle_WhenUserIsNotAuthenticated_ReturnsUnauthorized()
    {
        _currentUserService.UserId.Returns((Guid?)null);

        var result = await _sut.Handle(new GetLessonPlayerQuery(Guid.NewGuid()), default);

        result.Status.Should().Be(ResultStatus.Unauthorized);
    }

    [Fact]
    public async Task Handle_WhenLessonDoesNotExist_ReturnsNotFoundInsteadOfThrowing()
    {
        _currentUserService.UserId.Returns(Guid.NewGuid());
        var lessonId = Guid.NewGuid();

        var result = await _sut.Handle(new GetLessonPlayerQuery(lessonId), default);

        result.Status.Should().Be(ResultStatus.NotFound);
        result.Errors.Should().Contain($"Lesson with id '{lessonId}' was not found");
    }

    [Fact]
    public async Task Handle_WhenStudentIsNotEnrolled_ReturnsForbidden()
    {
        var lesson = CreateLesson();
        var studentId = Guid.NewGuid();
        _lessons.Add(lesson);
        _currentUserService.UserId.Returns(studentId);

        var result = await _sut.Handle(new GetLessonPlayerQuery(lesson.PublicId), default);

        result.Status.Should().Be(ResultStatus.Forbidden);
    }

    [Fact]
    public async Task Handle_WhenStudentIsEnrolled_MapsSectionsProgressAndSignedPlaybackUrl()
    {
        var studentId = Guid.NewGuid();
        var lesson = CreateLesson();
        lesson.Enrollments.Add(CreateEnrollment(studentId, expiresAt: Now.AddDays(10)));

        var sectionWithoutVideo = new Section
        {
            Id = 202,
            Title = "بدون فيديو",
            SortOrder = 1,
            TimeDuration = TimeDuration.FromMinutes(5).Value,
            PlaybackId = "legacy-playback-202",
            Progresses =
            [
                new SectionProgress
                {
                    StudentId = studentId,
                    IsCompleted = false,
                    WatchedSeconds = 12.5,
                },
            ],
        };

        var providerVideoId = Guid.NewGuid();
        var video = Video
            .Create(
                providerVideoId,
                providerVideoLibraryId: 1,
                title: "Section video",
                storageSizeBytes: 1024,
                durationInSeconds: 300,
                processingStatus: VideoStatus.Finished,
                thumbnailUrl: new Uri("https://cdn.example.com/thumb-101.jpg")
            )
            .Value;

        var readySection = new Section
        {
            Id = 101,
            Title = "شرح القاعدة",
            SortOrder = 2,
            TimeDuration = TimeDuration.FromMinutes(45).Value,
            Video = video,
            Progresses =
            [
                new SectionProgress
                {
                    StudentId = studentId,
                    IsCompleted = true,
                    WatchedSeconds = 2700,
                },
            ],
        };

        lesson.Sections.Add(sectionWithoutVideo);
        lesson.Sections.Add(readySection);
        _lessons.Add(lesson);
        _libraries.Add(CreateActiveLibrary(lesson.TeacherId!.Value));

        _currentUserService.UserId.Returns(studentId);
        _videoStreamServices
            .GenerateSecuredPlaybackUrl(
                CdnHostname,
                providerVideoId,
                ZoneSecurityKey,
                Arg.Any<TimeDuration>()
            )
            .Returns(new Uri("https://cdn.example.com/playlist.m3u8?token=abc"));
        _storageService
            .GetDownloadUrlAsync("poster.jpg")
            .Returns("https://cdn.example.com/poster.jpg");
        _videoStorageService
            .GetVideoUrlAsync("legacy-playback-202")
            .Returns("https://legacy.example.com/legacy-playback-202.m3u8");

        var result = await _sut.Handle(new GetLessonPlayerQuery(lesson.PublicId), default);

        result.IsSuccess.Should().BeTrue();

        var player = result.Value;
        player.Title.Should().Be("Unit 1");
        player.Subject.Should().Be("Math");
        player.Teacher.Should().Be("Ahmed Mostafa");
        player.Category.Should().Be("Math · Unit 1");
        player.VideoPoster.Should().Be("https://cdn.example.com/poster.jpg");
        player.ValidityDays.Should().Be(10);
        player.IsEnrollmentCompleted.Should().BeFalse();
        player.EnrollmentId.Should().NotBe(Guid.Empty);

        // Sections are ordered by SortOrder, not by insertion order.
        player.Sections.Should().HaveCount(2);
        player.Sections[0].SectionId.Should().Be(202);
        // Legacy playback id keeps the old url as the fallback.
        player
            .Sections[0]
            .ContentUrl.Should()
            .Be("https://legacy.example.com/legacy-playback-202.m3u8");
        player.Sections[0].PlaybackUrls.Should().BeNull();
        player.Sections[0].ThumbnailUrl.Should().BeNull();
        player.Sections[0].IsCompleted.Should().BeFalse();
        player.Sections[0].WatchedSeconds.Should().Be(12.5);

        player.Sections[1].SectionId.Should().Be(101);
        player.Sections[1].ContentUrl.Should().BeNull();
        player
            .Sections[1]
            .PlaybackUrls.Should()
            .Be("https://cdn.example.com/playlist.m3u8?token=abc");
        player.Sections[1].ThumbnailUrl.Should().Be("https://cdn.example.com/thumb-101.jpg");
        player.Sections[1].IsCompleted.Should().BeTrue();
        player.Sections[1].Progress.Should().Be(100);
        player.Sections[1].Duration.Seconds.Should().Be(45 * 60);
    }

    [Fact]
    public async Task Handle_WhenSectionVideoIsNotReady_LeavesPlaybackUrlsEmpty()
    {
        var studentId = Guid.NewGuid();
        var lesson = CreateLesson();
        lesson.Enrollments.Add(CreateEnrollment(studentId));
        lesson.Sections.Add(
            new Section
            {
                Id = 303,
                Title = "Processing",
                SortOrder = 1,
                Video = Video
                    .Create(
                        Guid.NewGuid(),
                        providerVideoLibraryId: 1,
                        title: "Processing video",
                        storageSizeBytes: 1024,
                        durationInSeconds: 300,
                        processingStatus: VideoStatus.Processing
                    )
                    .Value,
            }
        );
        _lessons.Add(lesson);
        _libraries.Add(CreateActiveLibrary(lesson.TeacherId!.Value));
        _currentUserService.UserId.Returns(studentId);

        var result = await _sut.Handle(new GetLessonPlayerQuery(lesson.PublicId), default);

        result.IsSuccess.Should().BeTrue();
        var section = result.Value.Sections.Should().ContainSingle().Subject;
        section.ContentUrl.Should().BeNull();
        section.PlaybackUrls.Should().BeNull();
        _videoStreamServices
            .DidNotReceive()
            .GenerateSecuredPlaybackUrl(
                Arg.Any<string>(),
                Arg.Any<Guid>(),
                Arg.Any<string>(),
                Arg.Any<TimeDuration>()
            );
    }

    [Fact]
    public async Task Handle_WhenTeacherHasNoActiveLibrary_LeavesPlaybackUrlsEmpty()
    {
        var studentId = Guid.NewGuid();
        var lesson = CreateLesson();
        lesson.Enrollments.Add(CreateEnrollment(studentId));
        lesson.Sections.Add(
            new Section
            {
                Id = 404,
                Title = "Ready but no library",
                SortOrder = 1,
                Video = Video
                    .Create(
                        Guid.NewGuid(),
                        providerVideoLibraryId: 1,
                        title: "Ready video",
                        storageSizeBytes: 1024,
                        durationInSeconds: 300,
                        processingStatus: VideoStatus.Finished
                    )
                    .Value,
            }
        );
        _lessons.Add(lesson);
        _currentUserService.UserId.Returns(studentId);

        var result = await _sut.Handle(new GetLessonPlayerQuery(lesson.PublicId), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.Sections.Should().ContainSingle().Which.ContentUrl.Should().BeNull();
    }

    [Fact]
    public async Task Handle_WhenEnrollmentHasExpired_FallsBackToThirtyValidityDays()
    {
        var studentId = Guid.NewGuid();
        var lesson = CreateLesson();
        lesson.Enrollments.Add(CreateEnrollment(studentId, expiresAt: Now.AddDays(-3)));
        _lessons.Add(lesson);

        _currentUserService.UserId.Returns(studentId);

        var result = await _sut.Handle(new GetLessonPlayerQuery(lesson.PublicId), default);

        result.IsSuccess.Should().BeTrue();
        result.Value.ValidityDays.Should().Be(30);
    }

    private static Lesson CreateLesson()
    {
        var teacher = new Teacher
        {
            Subject = "Math",
            FullName = FullName.Create("Ahmed", "Mostafa").Value,
        };

        var lesson = Lesson
            .Create(
                title: "Unit 1",
                description: "Intro unit",
                prerequisiteId: null,
                isPublished: true,
                outcomes: ["Outcome A"],
                teacherId: Guid.CreateVersion7(),
                price: 100m,
                currency: "EGP",
                durationInSeconds: 3600
            )
            .Value;

        lesson.Teacher = teacher;
        lesson.ImageThumbnailUrl = "poster.jpg";

        return lesson;
    }

    private static Enrollment CreateEnrollment(Guid studentId, DateTimeOffset? expiresAt = null)
    {
        var enrollment = Enrollment
            .Create(
                studentId,
                lessonId: 1,
                EnrollmentMethod.TeacherGrant,
                startDate: Now.AddDays(-5),
                endDate: expiresAt ?? Now.AddDays(30)
            )
            .Value;

        return enrollment;
    }

    private static VideoLibrary CreateActiveLibrary(Guid teacherId)
    {
        var library = VideoLibrary.Create(teacherId).Value;
        library.ConfigureProviderCredentials(
            providerId: 1,
            libraryApiKey: "library-api-key",
            readOnlyApiKey: "read-only-api-key",
            pullZoneId: 1
        );
        library.ConfigureExternalProvider(CdnHostname, ZoneSecurityKey);
        library.MarkAsActive();
        return library;
    }
}
