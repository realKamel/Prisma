using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.Quizzes.Dtos;

namespace Prisma.Application.Features.Quizzes.Queries.GetLessonsAvailableForQuiz;

public sealed record GetLessonsAvailableForQuizQuery : IQuery<Result<List<LessonOptionDto>>>;
