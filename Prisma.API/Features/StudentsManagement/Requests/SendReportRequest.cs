namespace Prisma.API.Features.StudentsManagement.Requests;

public sealed record SendReportRequest(
    IList<Guid> StudentIds,
    string ReportType,
    string DateFrom,
    string DateTo
);
