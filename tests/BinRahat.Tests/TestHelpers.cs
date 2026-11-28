using AutoMapper;
using BinRahat.Web.Data;
using BinRahat.Web.Data.Interceptors;
using BinRahat.Web.Mapping;
using BinRahat.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace BinRahat.Tests;

internal sealed class FakeCurrentUser(string name = "tester@binrahat.local") : ICurrentUserService
{
    public string? UserId => "test-user";
    public string? Email => name;
    public string? FullName => "Test User";
    public bool IsAuthenticated => true;
    public bool IsInRole(string role) => false;
    public string AuditName => name;
}

internal static class TestHelpers
{
    public static ApplicationDbContext CreateContext(ICurrentUserService? user = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(new AuditSaveChangesInterceptor(user ?? new FakeCurrentUser(), TimeProvider.System))
            .Options;
        return new ApplicationDbContext(options);
    }

    public static IMapper CreateMapper() =>
        new MapperConfiguration(cfg => cfg.AddMaps(typeof(CategoryProfile).Assembly), NullLoggerFactory.Instance).CreateMapper();
}

internal sealed class NoHttpClientFactory : IHttpClientFactory
{
    public HttpClient CreateClient(string name) => new();
}

internal sealed class TestOptions<T>(T value) : Microsoft.Extensions.Options.IOptionsMonitor<T>
{
    public T CurrentValue => value;
    public T Get(string? name) => value;
    public IDisposable? OnChange(Action<T, string?> listener) => null;
}
