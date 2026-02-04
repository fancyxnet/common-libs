using A.Demo;
using A.Demo.Service;
using Cracker.AspNetCore;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.AddApplication<DemoModule>();

var app = builder.Build();

app.InitializeApplication();

app.MapGet("/user/{id}", ([FromRoute] long id, [FromServices] IUserService userService) =>
{
    return userService.GetUserNameAsync(id);
});

app.Run();