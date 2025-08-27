using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();


app.Use(async (context, next) =>
{
    if (context.Request.Path == "/" && !context.Request.Query.ContainsKey("admin"))
    {
        await context.Response.WriteAsync("Welcome to the Student Portal");
    }
    else
    {
        await next();
    }
});


app.Map("/students", studentsApp =>
{
    studentsApp.Use(async (context, next) =>
    {
        Console.WriteLine("Inside Students branch");
        await next();
    });

    studentsApp.Run(async context =>
    {
        await context.Response.WriteAsync("Student Management Section");
    });
});

app.Map("/teachers", teachersApp =>
{
    teachersApp.Run(async context =>
    {
        await context.Response.WriteAsync("Teacher Management Section");
    });
});


app.MapWhen(context =>
{
    return context.Request.Query.ContainsKey("admin") &&
           context.Request.Query["admin"] == "true";
},
adminApp =>
{
    adminApp.Run(async context =>
    {
        await context.Response.WriteAsync("Admin Dashboard");
    });
});


app.UseWhen(context => context.Request.Path.StartsWithSegments("/api"),
apiApp =>
{
    apiApp.Use(async (context, next) =>
    {
        Console.WriteLine("API Request detected");
        await next();
    });
});


app.Run(async context =>
{
    await context.Response.WriteAsync("Page Not Found");
});


app.Run();
