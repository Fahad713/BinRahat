using BinRahat.Web.Models.Options;
using BinRahat.Web.Services.Interfaces;
using Microsoft.Extensions.Options;

namespace BinRahat.Web.Services.Sales;

/// <summary>
/// Background job: every "Checkout:ExpiryCheckMinutes" it asks <see cref="IOrderService"/> to cancel
/// orders that were never confirmed (no SMS code, no payment) so their stock goes back on sale.
/// </summary>
public class UnconfirmedOrderCleanupService(
    IServiceScopeFactory scopeFactory,
    IOptionsMonitor<CheckoutSettings> options,
    ILogger<UnconfirmedOrderCleanupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Give the app a moment to finish starting (database migration and seeding).
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var orders = scope.ServiceProvider.GetRequiredService<IOrderService>();
                var cancelled = await orders.CancelExpiredUnconfirmedAsync(stoppingToken);
                if (cancelled > 0) logger.LogInformation("Cancelled {Count} unconfirmed order(s)", cancelled);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Unconfirmed order cleanup failed");
            }

            var minutes = Math.Max(1, options.CurrentValue.ExpiryCheckMinutes);
            await Task.Delay(TimeSpan.FromMinutes(minutes), stoppingToken);
        }
    }
}
