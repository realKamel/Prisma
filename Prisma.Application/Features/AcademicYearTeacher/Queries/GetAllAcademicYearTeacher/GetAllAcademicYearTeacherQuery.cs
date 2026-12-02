using Ardalis.Result;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.AcademicYears.Dtos;

namespace Prisma.Application.Features.AcademicYearTeacher.Queries.GetAllAcademicYearTeacher;

public sealed record GetAllAcademicYearTeacherQuery : IQuery<Result<List<AcademicYearOptionDto>>>;
