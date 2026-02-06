using A.Demo;
using A.Demo.Service;
using Cracker.AspNetCore;
using Cracker.AssemblyScanner;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

AssemblyManager.Instance.Initialize(options => { options.CustomFilter = a => a.FullName == "A.Demo"; });

var builder = WebApplication.CreateBuilder(args);

builder.AddApplication<DemoModule>();

var app = builder.Build();

app.InitializeApplication();

app.MapGet("/user/{id}", ([FromRoute] long id, [FromServices] IUserService userService) =>
{
    return userService.GetUserNameAsync(id);
});

app.MapGet("/order/createmockdata/{startId}", ([FromServices] DemoDbContext context, [FromRoute] int startId) =>
{
    for (int i = startId; i < startId + 10; i++)
    { 
        var now = DateTime.Now;
        context.Add(new Order
        {
            Id = i,
            OrderNo = $"{now.Ticks}",
            Amount = 100,
            CreateTime = i % 2 == 0 ? now : now.AddYears(-1)
        });
    }
    return context.SaveChangesAsync();
});

app.MapGet("/order/mockdata/{year}", ([FromServices] DemoDbContext context, [FromRoute] int year) =>
{
    return context.Order.Where(x => x.CreateTime.Year == year).ToListAsync();
});

app.Run();