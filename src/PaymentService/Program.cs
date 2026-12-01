using PaymentService.Infra;
using PaymentService.Infra.Data;
using Ticketmaster.BuildingBlocks.Hosting;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults<PaymentDbContext>("PaymentDb");
builder.Services.AddInfra(builder.Configuration);

var app = builder.Build();

await app.UseServiceDefaultsAsync<PaymentDbContext>();

app.Run();
