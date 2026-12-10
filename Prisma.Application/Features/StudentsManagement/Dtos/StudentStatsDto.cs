namespace Prisma.Application.Features.StudentsManagement.Dtos;

public sealed record StudentStatsDto(int Lessons, decimal AvgQuiz, int Hours, int Pending);
