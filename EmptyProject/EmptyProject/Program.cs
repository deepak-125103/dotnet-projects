//var builder = WebApplication.CreateBuilder(args);
//var app = builder.Build();
//app.Run(async context =>
//{
//    await context.Response.WriteAsync("Hello world this is Deepak joshi");
//});
//app.Run();

//======================================================

//var builder = WebApplication.CreateBuilder(args);
//var app = builder.Build();
//app.Use(async (context, next) => 
//{
//    Console.WriteLine("Requesting Pipeline " + context.Request.Path);
//    await next();
//    Console.WriteLine("Response going out " + context.Response.StatusCode);
//});

//app.Run(async context => 
//{
//    await context.Response.WriteAsynce("hello from pipeline!");
//});


//=======================  Basic Routing Without Controllers (Minimal Endpoints  ===============================


//var builder = WebApplication.CreateBuilder(args);
//var app = builder.Build();

//app.MapGet("/", () => "Welcome to Home Page");
//app.MapGet("/about", () => "Welcome to about page");
//app.MapGet("/contact", () => "Welcomr to contact page");
//app.MapGet("/time", () => DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss"));

//app.Run();

//========================================================



