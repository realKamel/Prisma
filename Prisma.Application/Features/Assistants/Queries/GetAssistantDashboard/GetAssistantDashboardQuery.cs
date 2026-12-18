using Ardalis.Result;
using MediatR;

namespace Prisma.Application.Features.Assistants.Queries.GetAssistantDashboard;

public record GetAssistantDashboardQuery : IRequest<Result<GetAssistantDashboardResponse>>;

// ═══════════════════════════════════════════════════════════════
//  Response DTOs
// ═══════════════════════════════════════════════════════════════

public class GetAssistantDashboardResponse
{
    public DashboardTeacher Teacher { get; set; } = new(string.Empty, string.Empty);
    public List<KpiTile> Kpis { get; set; } = [];
    public List<DashboardTask> Tasks { get; set; } = [];
    public List<ActivityItem> Activities { get; set; } = [];
}

public record DashboardTask(string Id, int Count);

public record DashboardTeacher(string Name, string SupervisorName);

public record KpiTile(string Id, int Value, double Delta, string Trend);

public record ActivityItem(long Id, string Action, string TableName, DateTimeOffset CreatedAt);