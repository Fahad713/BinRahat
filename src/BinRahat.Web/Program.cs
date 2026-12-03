using BinRahat.Web.Data.Configuration;
using BinRahat.Web.Data.Seed;
using BinRahat.Web.Extensions;
using BinRahat.Web.Services.Interfaces;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Settings saved in the admin (payment keys, email, SMS) override the configuration files.
var storeConfiguration = new StoreConfigurationSource();
((IConfigurationBuilder)builder.Configuration).Add(storeConfiguration);

// ---------- Services ----------
builder.Services.AddSingleton(storeConfiguration.Provider);
builder.Services.AddDatabase(builder.Configuration);
builder.Services.AddStoreIdentity();
builder.Services.AddRepositories();
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddAdminServices();

builder.Services.AddAutoMapper(cfg =>
{
    // Optional: a free AutoMapper community licence key removes the startup licence warning.
    cfg.LicenseKey = builder.Configuration["AutoMapper:LicenseKey"];
}, typeof(Program));

builder.Services.AddMemoryCache();
builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = false;
});
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ---------- Database: migrate + seed, then load the admin's saved settings ----------
await DbSeeder.SeedAsync(app.Services);
using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.GetRequiredService<IIntegrationSettingsService>().ApplyToConfigurationAsync();
}

// ---------- Pipeline ----------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error/500");
    app.UseHsts();
}

app.UseResponseCompression();
app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseHttpsRedirection();

// Images uploaded in the admin (not part of the build, so MapStaticAssets doesn't know them).
var uploadsPath = Path.Combine(app.Environment.WebRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
    OnPrepareResponse = ctx => ctx.Context.Response.Headers.CacheControl = "public,max-age=2592000,immutable"
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
