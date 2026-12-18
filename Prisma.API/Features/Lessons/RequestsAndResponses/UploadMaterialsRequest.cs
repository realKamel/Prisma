using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.API.Features.Lessons.RequestsAndResponses;

public sealed record UploadMaterialsRequest(int LessonId, IList<IFormFile> Files)
    : ICommand<Result<string>>;
