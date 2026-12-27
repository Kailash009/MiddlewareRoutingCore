var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

//app.Use(async (context,next) =>
//{
//    await context.Response.WriteAsync("Hello First MiddleWare..\n");
//    await next();
//});

//app.Use(async (context,next) =>
//{
//    await context.Response.WriteAsync("Hello Second MiddleWare..\n");
//    await next();
//});

//app.Run(async (context) =>
//{
//    await context.Response.WriteAsync("Hello Third MiddleWare..\n");
//});

//app.MapDefaultControllerRoute();

//app.MapControllerRoute(  // Routing.
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}"
//    );

app.MapControllers(); // Attribute Based Routing.

app.Run();
