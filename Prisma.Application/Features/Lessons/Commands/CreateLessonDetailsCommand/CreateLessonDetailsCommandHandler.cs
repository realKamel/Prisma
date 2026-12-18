using Ardalis.Result;
using Microsoft.AspNetCore.Http;
using Prisma.Application.Abstractions.Identity;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Abstractions.ObjectStorage;
using Prisma.Application.Common.Constants;
using Prisma.Application.Features.Lessons.Helpers;
using Prisma.Domain.Aggregates.ObjectLibraryAggregate;
using Prisma.Domain.Entities.LessonAggregate;
using Prisma.Domain.Entities.UserAggregate;
using Prisma.Domain.Interfaces;
using Prisma.Domain.Specifications.Lessons;
using Prisma.Domain.Specifications.ObjectStorageSpec;
using Prisma.Domain.ValueObjects.ContentDomain;

namespace Prisma.Application.Features.Lessons.Commands.CreateLessonDetailsCommand;

internal sealed class CreateLessonDetailsCommandHandler(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IIdentityService userManager,
    IStorageService storageService
) : ICommandHandler<CreateLessonDetailsCommand, Result<CreateLessonResponse>>
{
    public async Task<Result<CreateLessonResponse>> Handle(
        CreateLessonDetailsCommand request,
        CancellationToken cancellationToken
    )
    {
        var userId = currentUserService.UserId;

        if (userId is null)
        {
            return Result.Unauthorized();
        }

        var teacherIdResult = await ResolveTeacherId(
            userId.Value,
            request.TeacherId,
            cancellationToken
        );

        if (!teacherIdResult.IsSuccess)
        {
            return teacherIdResult.Map();
        }

        var lessonResult = Lesson.Create(
            title: request.Title,
            description: request.Description,
            prerequisiteId: request.PrerequisiteLessonId,
            isPublished: request.IsPublished,
            outcomes: [.. request.Outcomes],
            teacherId: teacherIdResult.Value,
            price: request.Price,
            currency: request.Currency,
            durationInSeconds: request.ValidityDurationInSeconds
        );

        if (!lessonResult.IsSuccess)
        {
            lessonResult.Map();
        }

        var lesson = lessonResult.Value;

        var objectStorageRepository = unitOfWork.GetOrCreateRepository<ObjectStorage, Guid>();

        var objectStorageLibrary = await objectStorageRepository.FirstOrDefaultAsync(
            new ObjectStorageByTeacherId(teacherIdResult.Value),
            cancellationToken
        );

        if (objectStorageLibrary is null)
        {
            return Result.Error(
                "Teacher/Workspace don't have a storing space, Please Contact Technical Support"
            );
        }

        if (request.ImageFile != null && request.ImageFile.Length > 0)
        {
            lesson.ImageThumbnailUrl = await HandleLessonCover(
                request.ImageFile,
                lessonResult.Value.PublicId,
                objectStorageLibrary.BucketName,
                cancellationToken
            );
        }

        if (request.Chapters != null)
        {
            int order = 1;
            foreach (var ch in request.Chapters)
            {
                lesson.Sections.Add(
                    new Section
                    {
                        Title = ch.Name,
                        ContentURL = ch.VideoFileName?.Split('.')[0],
                        SortOrder = order++,
                        PlaybackId = ch.VideoFileName?.Split('.')[0],
                        AssetId = ch.VideoFileName?.Split('.')[0],
                        // Duration = TimeSpan.FromSeconds(ch.VideoDurationSeconds),
                        TimeDuration = TimeDuration.Create(ch.VideoDurationSeconds),
                    }
                );
            }
        }

        if (
            request.AssignmentEnabled
            && request.AssignmentFile != null
            && request.AssignmentFile.Length > 0
        )
        {
            var storageKey =
                UrlsHelper.ConstructLessonAssignmentObjectKey(
                    lessonResult.Value.PublicId,
                    Guid.NewGuid()
                ) + Path.GetExtension(request.AssignmentFile.FileName);

            await using var stream = request.AssignmentFile.OpenReadStream();

            await storageService.UploadFileAsync(
                objectStorageLibrary.BucketName,
                storageKey,
                stream,
                request.AssignmentFile.ContentType,
                cancellationToken
            );

            lesson.Assignment = new Assignment
            {
                Title = Path.GetFileNameWithoutExtension(request.AssignmentFile.FileName),
                ContentURL = storageKey,
                DueDate =
                    request.AssignmentDueDate?.ToUniversalTime()
                    ?? DateTimeOffset.UtcNow.AddDays(7),
                TotalMarks = 10,
            };
        }

        if (request.AcademicYearIds != null && request.AcademicYearIds.Count != 0)
        {
            var academicYearIds = request.AcademicYearIds.Distinct().ToList();
            var academicYearRepository = unitOfWork.GetOrCreateRepository<AcademicYear, int>();

            var validYears = await academicYearRepository.ListAsync(
                new AcademicYearsByIdsSpecification(academicYearIds),
                cancellationToken
            );

            if (validYears.Count != academicYearIds.Count)
                return Result.Error("invalid academic year");

            foreach (var yearId in academicYearIds)
            {
                lesson.AcademicYears.Add(new AcademicYearLesson { AcademicYearId = yearId });
            }
        }

        var lessonDurationInSeconds = request.Chapters?.Sum(ch => ch.VideoDurationSeconds) ?? 0;

        lesson.TimeDuration = TimeDuration.Create(lessonDurationInSeconds);

        var lessonRepository = unitOfWork.GetOrCreateRepository<Lesson, int>();

        lessonRepository.Add(lesson);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        List<int> sectionIds = [.. lesson.Sections.Select(s => s.Id)];

        var response = new CreateLessonResponse(lesson.Id, sectionIds);

        return response;
    }

    private async Task<Result<Guid>> ResolveTeacherId(
        Guid userId,
        Guid? teacherIdInRequest,
        CancellationToken cancellationToken
    )
    {
        var user = await userManager.FindByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            return Result.Unauthorized();
        }

        Guid? teacherId;

        if (
            !currentUserService.IsInAnyRole(
                [AppRoles.Assistant, AppRoles.Teacher, AppRoles.Admin],
                cancellationToken
            )
        )
        {
            return Result.Unauthorized("Only teachers and assistants can create lessons.");
        }

        if (currentUserService.Role == AppRoles.Teacher)
        {
            teacherId = user.Id;
        }
        else if (currentUserService.Role == AppRoles.Assistant)
        {
            if (user is not Assistant assistant)
            {
                return Result.Error("Assistant record is missing teacher assignment.");
            }

            if (assistant.TeacherId is null)
            {
                return Result.Error("This assistant is not assigned to a teacher.");
            }

            teacherId = assistant.TeacherId;
        }
        else // Admin
        {
            if (teacherIdInRequest is not null) { }
            else
            {
                return Result.Error("Admin-created lessons require an explicit teacher.");
            }

            var teacherExists =
                await userManager.FindByIdAsync(teacherIdInRequest.Value, cancellationToken)
                is Teacher;

            if (!teacherExists)
            {
                return Result.Error("Specified teacher does not exist.");
            }

            teacherId = teacherIdInRequest;
        }

        return teacherId;
    }

    private async Task<string> HandleLessonCover(
        IFormFile imageFile,
        Guid lessonPublicId,
        string objectStorageBucketName,
        CancellationToken cancellationToken
    )
    {
        var storageKey =
            UrlsHelper.ConstructLessonCoverFileObjectKey(lessonPublicId)
            + Path.GetExtension(imageFile.FileName);

        await using var stream = imageFile.OpenReadStream();

        await storageService.UploadFileAsync(
            objectStorageBucketName,
            storageKey,
            stream,
            imageFile.ContentType,
            cancellationToken
        );
        return storageKey;
    }
}
