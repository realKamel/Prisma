using Ardalis.Result;
using MediatR;
using Prisma.Application.Abstractions.Messaging;

namespace Prisma.Application.Features.StudentsManagement.Commands.SendReport;

public sealed record SendReportCommand(
    IList<Guid> StudentIds,
    string ReportType,
    string DateFrom,
    string DateTo
) : ICommand<Result>;
