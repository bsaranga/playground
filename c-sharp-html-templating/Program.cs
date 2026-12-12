using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = "assets"
});

builder.Services.AddRazorPages(options => {
    options.RootDirectory = "/features";
});

builder.Services.AddResponseCaching();
builder.Services.AddHttpsRedirection(options => options.HttpsPort = 3001);

var app = builder.Build();

app.UseAllowList();

app.UseHttpsRedirection();
app.UseResponseCaching();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = "public, max-age=300";
    }
});

app.Urls.Add("http://localhost:3000");
app.Urls.Add("https://localhost:3001");

app.MapRazorPages();
app.Run();