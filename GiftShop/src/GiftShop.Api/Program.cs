using GiftShop.Api.Orders;
using GiftShop.Domain.Orders;
using GiftShop.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();

var app = builder.Build();

app.MapOrderEndpoints();

app.Run();
