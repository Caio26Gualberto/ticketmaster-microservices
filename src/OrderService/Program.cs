using OrderService.Infra;
using OrderService.Infra.Data;
using Ticketmaster.BuildingBlocks.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults<OrderDbContext>("OrderDb");
builder.Services.AddInfra(builder.Configuration);

var app = builder.Build();

await app.UseServiceDefaultsAsync<OrderDbContext>();

app.Run();
