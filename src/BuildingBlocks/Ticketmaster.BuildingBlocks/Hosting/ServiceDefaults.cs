using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Scalar.AspNetCore;
using Ticketmaster.BuildingBlocks.Data;
using Ticketmaster.BuildingBlocks.Middlewares;
using Ticketmaster.BuildingBlocks.Repository;

namespace Ticketmaster.BuildingBlocks.Hosting
{
    public static class ServiceDefaults
    {
        public static WebApplicationBuilder AddServiceDefaults<TContext>(
            this WebApplicationBuilder builder,
            string connectionStringName)
            where TContext : AppDbContextBase
        {
            var connectionString = builder.Configuration.GetConnectionString(connectionStringName)
                ?? throw new InvalidOperationException($"ConnectionStrings:{connectionStringName} não configurada.");

            builder.Services.AddDbContext<TContext>(options => options.UseNpgsql(connectionString));
            builder.Services.AddScoped<AppDbContextBase>(sp => sp.GetRequiredService<TContext>());
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();
            builder.Services.AddHealthChecks().AddDbContextCheck<TContext>("database");

            return builder;
        }

        public static async Task UseServiceDefaultsAsync<TContext>(this WebApplication app)
            where TContext : AppDbContextBase
        {
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<TContext>();
                await context.Database.MigrateAsync();
            }

            app.MapHealthChecks("/health");
            app.MapControllers();
        }
    }
}
