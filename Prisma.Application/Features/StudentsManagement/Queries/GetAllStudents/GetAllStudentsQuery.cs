using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Messaging;
using Prisma.Application.Features.StudentsManagement.Dtos;

namespace Prisma.Application.Features.StudentsManagement.Queries.GetAllStudents;

public sealed record GetAllStudentsQuery : IQuery<Result<List<StudentListItemDto>>>;
