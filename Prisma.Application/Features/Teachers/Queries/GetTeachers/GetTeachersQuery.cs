using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.Teachers.Queries.GetTeachers;

public sealed record GetTeachersQuery() : IQuery<Result<List<TeacherDto>>>;

public sealed record TeacherDto(
    string Id,
    string Name,
    string Phone,
    string Subject,
    int Students,
    decimal Revenue,
    string Status // active | pending | suspended
);
