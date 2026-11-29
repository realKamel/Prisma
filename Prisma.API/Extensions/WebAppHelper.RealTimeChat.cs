using Prisma.API.Features.Chats;
using Prisma.API.Features.Notifications;
using Prisma.Application.Abstractions.Chatting;
using Prisma.Application.Abstractions.Notification;
using Prisma.Infrastructure.Chatting;
using Prisma.Infrastructure.Notifications;
using Prisma.Infrastructure.RealTime;

namespace Prisma.API.Extensions;

public static partial class WebAppHelper
{
    internal static void AddRealTimeServices(this IServiceCollection services)
    {
        // Binds the infrastructure bridge to the concrete presentation-layer hub.
        services.AddScoped<IChatHubService, ChatHubService<ChatHub>>();
        services.AddScoped<INotificationHubService, NotificationHubService<NotificationHub>>();
    }

    internal static void MapHubs(this WebApplication app)
    {
        app.MapHub<ChatHub>("api/hubs/chat");
        app.MapHub<NotificationHub>("api/hubs/notifications");
    }
}
