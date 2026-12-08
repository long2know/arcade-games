var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var pathBase = app.Configuration["BASE_URL"]?.TrimEnd('/');
if (!string.IsNullOrEmpty(pathBase))
{
    app.UsePathBase(pathBase);
}

app.UseDefaultFiles();
app.UseRouting();
app.MapStaticAssets();
app.Run();
