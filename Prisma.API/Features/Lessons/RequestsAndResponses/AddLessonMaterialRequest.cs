namespace Prisma.API.Features.Lessons.RequestsAndResponses;

public sealed record AddLessonMaterialRequest(string FileName, string ContentType, long Size);
