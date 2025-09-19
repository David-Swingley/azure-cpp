var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Use(async (ctx, next) =>
{
    await next();

    if (ctx.Response is {StatusCode: 404, HasStarted: false})
    {
        ctx.Response.StatusCode = 503;
        ctx.Response.ContentType = "text/html";

        var content = File.OpenRead("wwwroot/index.html");
        await content.CopyToAsync(ctx.Response.Body);
    }
});

app.UseStaticFiles();

app.Run();
