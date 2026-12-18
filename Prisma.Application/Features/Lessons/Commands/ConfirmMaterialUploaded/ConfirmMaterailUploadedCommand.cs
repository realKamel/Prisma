using Ardalis.Result;
using Prisma.Application.Abstractions.Authorization;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Common.Constants;

namespace Prisma.Application.Features.Lessons.Commands.ConfirmMaterialUploaded;

public sealed record ConfirmMaterialUploadedCommand(Guid PublicLessonId, int MaterialId)
    : ICommand<Result>,
        IAuthorizableRequest
{
    public IReadOnlyList<string> RequiredRoles { get; } = [AppRoles.Assistant, AppRoles.Teacher];
    public IReadOnlyList<string> RequiredPermissions { get; } = [];
}
