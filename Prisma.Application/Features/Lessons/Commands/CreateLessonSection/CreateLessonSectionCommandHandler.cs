using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.VideoServices;
using Prisma.Application.Common.Constants;
using Prisma.Application.Features.Lessons.Dtos;
using Prisma.Application.Features.Lessons.Helpers;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;

namespace Prisma.Application.Features.Lessons.Commands.CreateLessonSection;

internal sealed class CreateLessonSectionCommandHandler(
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork,
    IVideoStreamServices streamServices,
    ILibraryQueryService libraryQueryService,
    TimeProvider timeProvider
)
    : IRequestHandler<
        CreateLessonSectionCommand,
        Result<CreateSectionAndAttachVideoUploadLinkResponse>
    >
{
    public async Task<Result<CreateSectionAndAttachVideoUploadLinkResponse>> Handle(
        CreateLessonSectionCommand request,
        CancellationToken cancellationToken
    )
    {
        if (currentUserService.UserId is not { } userId)
        {
            return Result.Unauthorized();
        }

        var lessonRepo = unitOfWork.GetOrCreateRepository<Lesson, int>();

        var lesson = await lessonRepo.FirstOrDefaultAsync(
            new LessonByPublicId(request.LessonId),
            cancellationToken
        );

        if (lesson is null)
        {
            return Result.NotFound(
                $"Lesson with ID {request.LessonId} was not found, or it has no available sections."
            );
        }

        var library = await GetLibraryInfo(userId, cancellationToken);

        if (library is null)
        {
            return Result.NotFound("Teacher's library isn't found.");
        }

        if (
            library.ProviderLibraryId is not { } providerLibraryId
            || string.IsNullOrWhiteSpace(library.LibraryApiKey)
        )
        {
            return Result.Error("The user's library isn't active yet. Try again later.");
        }

        var createdVideoResult = await streamServices.CreateVideoAsync(
            providerLibraryId,
            library.LibraryApiKey,
            request.Title,
            cancellationToken
        );

        if (!createdVideoResult.IsSuccess)
        {
            return createdVideoResult.Map();
        }

        var video = createdVideoResult.Value;

        video.AttachToLibrary(library.VideoLibraryId);

        var sectionResult = CreateSection(
            lesson,
            request.Title,
            request.IsPreviewable,
            request.VideoDurationInSeconds
        );

        var section = sectionResult.Value;

        section.AttachVideo(video);

        lesson.AddSection(section);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        //TODO: this must be fixed
        var expiryTime = timeProvider.GetUtcNow().AddDays(1).ToUnixTimeSeconds();

        var signature = TusUploadSigner.GenerateUploadSignature(
            providerLibraryId,
            library.LibraryApiKey,
            expiryTime,
            video.ProviderVideoId
        );

        return new CreateSectionAndAttachVideoUploadLinkResponse(
            SectionId: section.PublicId,
            VideoId: video.ProviderVideoId,
            LibraryId: providerLibraryId,
            ExpirationTime: expiryTime,
            Signature: signature
        );
    }

    private async Task<LibraryMainInfoReadModel?> GetLibraryInfo(
        Guid userId,
        CancellationToken cancellationToken
    )
    {
        return currentUserService.Role switch
        {
            AppRoles.Teacher => await libraryQueryService.GetLibraryInfoFromTeacher(
                userId,
                cancellationToken
            ),

            AppRoles.Assistant => await libraryQueryService.GetLibraryInfoFromAssistant(
                userId,
                cancellationToken
            ),

            _ => null,
        };
    }

    private static Result<Section> CreateSection(
        Lesson lesson,
        string title,
        bool isPreviewable,
        long videoDurationInSeconds
    )
    {
        var sections = lesson.Sections;

        var sortOrder = sections.LastOrDefault()?.SortOrder ?? 0;

        return Section.Create(title, lesson.Id, sortOrder, isPreviewable, videoDurationInSeconds);
    }
}
