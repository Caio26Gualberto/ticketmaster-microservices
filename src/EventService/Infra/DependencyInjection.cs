using EventService.Application.Events;
using EventService.Application.Events.Interfaces;
using EventService.Application.Tickets.Interfaces;
using EventService.Infra.Data.Repositories.Tickets;

namespace EventService.Infra
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfra(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<IEventAppService, EventAppService>();

            return services;
        }
    }
}
