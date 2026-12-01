using EventService.Infra;
using EventService.Infra.Data;
using Ticketmaster.BuildingBlocks.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults<EventDbContext>("EventDb");
builder.Services.AddInfra(builder.Configuration);

var app = builder.Build();

await app.UseServiceDefaultsAsync<EventDbContext>();

app.Run();
