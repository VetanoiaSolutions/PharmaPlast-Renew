using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Pharmaplast.API.Extensions;
using Pharmaplast.Application;
using Pharmaplast.Domain.IRepository;
using Pharmaplast.Domain.Setting;
using Pharmaplast.Infrastructure;
using Pharmaplast.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ── Service registration: ONE extension method per layer ───────────────────────
builder.Services.AddInfrastructureServices(builder.Configuration);   // DbContext (Postgres), Identity, UnitOfWork, file storage
builder.Services.RegisterApplicationServices();                      // business services + validators
builder.Services.AddWebApplicationServices(builder.Configuration);   // controllers, JWT auth, Swagger, CORS
builder.Services.AddPharmaplastRateLimits();
builder.Services.Configure<JWT>(builder.Configuration.GetSection("JWT"));
builder.Services.Configure<StorageSettings>(builder.Configuration.GetSection("Storage"));
// A relative Storage:RootPath is resolved against the API folder, never the process's current directory.
builder.Services.PostConfigure<StorageSettings>(s => s.RootPath = Path.GetFullPath(s.RootPath, builder.Environment.ContentRootPath));
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// ── Database: apply pending migrations + seed ──────────────────────────────────
if (app.Configuration.GetValue("Database:MigrateOnStartup", true))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    var initializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();
    await initializer.InitializeDatabaseAsync();
    await initializer.InitializeIdentityAsync();
}

// ── HTTP pipeline (ORDER MATTERS) ──────────────────────────────────────────────
app.UseCustomExceptionHandling();   // first, so it catches everything below
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Uploaded images: /uploads/<yyyy>/<MM>/<file>. Files never change once written, so browsers may cache them.
var storage = app.Services.GetRequiredService<Microsoft.Extensions.Options.IOptions<StorageSettings>>().Value;
Directory.CreateDirectory(storage.RootPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(storage.RootPath),
    RequestPath = storage.PublicBaseUrl,
    OnPrepareResponse = ctx =>
    {
        ctx.Context.Response.Headers.CacheControl = "public, max-age=2592000";
        ctx.Context.Response.Headers.XContentTypeOptions = "nosniff";
    }
});

app.UseHttpsRedirection();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }   // lets integration tests use WebApplicationFactory<Program>
