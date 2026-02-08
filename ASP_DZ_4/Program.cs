using ASP_DZ_4.Interface;
using ASP_DZ_4.Models;
using ASP_DZ_4.Repositories;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
builder.AddUserServices();

var app = builder.Build();

var usersService = app.Services.GetService<IUserRepository>();

app.Map("/", async (context) =>
{
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.SendFileAsync("html/index.html");
    context.Response.Redirect("/users");
    
});

app.MapGet("/users", async (HttpContext context) =>
{
    
    return usersService?.GetAll() is IEnumerable<User> users ? Results.Ok(users) : Results.NotFound();

});

app.MapGet("/users/{id:int}", async (HttpContext context, int id) =>
{
    return usersService.GetById(id) is User user ? Results.Ok(user) : Results.NotFound();

});

app.MapPost("/users/create", async (HttpContext context) =>
{
    var request = context.Request;
    var form = await request.ReadFormAsync();

    var name = form["Name"].ToString();
    var email = form["Email"].ToString();

    var user = new User { Name = name, Email = email };

    var create = usersService.Add(user);

    return Results.Ok(create);

});

app.MapPut("/users/{id:int}", async (HttpContext context, int id) =>
{
    var request = context.Request;
    var form = await request.ReadFormAsync();

    var name = form["Name"].ToString();
    var email = form["Email"].ToString();

    var user = new User {Id=id, Name = name, Email = email };

    return usersService.Update(user) is User update ?
        Results.Ok(update) :
        Results.NotFound();
});

app.MapDelete("/users/{id:int}", async (HttpContext context, int id) =>
{
    return usersService.Delete(id) ? Results.Ok() : Results.NotFound();
});

app.MapFallback(async context =>
{
    await context.Response.WriteAsync("Routed to fallback endpoint");
});

app.Run();
