using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.StudentsManagement.Dtos;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetStudentDetails;

public sealed record GetStudentDetailsQuery(Guid StudentId) : IQuery<Result<StudentListItemDto>>;
