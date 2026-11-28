using BinRahat.Web.Models.Entities.Sales;
using BinRahat.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Data.Seed;

/// <summary>
/// Sample discount codes for trying the cart (Development, "Seed:SampleCatalog" = true).
/// Codes are added only when the table is empty; real codes come from the admin in phase 5.
/// </summary>
public static class SampleDiscountSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.DiscountCodes.AnyAsync()) return;

        context.DiscountCodes.AddRange(
            new DiscountCode { Code = "WELCOME10", Description = "10% off your first order (up to Rs 2,000)", Type = DiscountType.Percentage, Value = 10, MaximumDiscountAmount = 2000 },
            new DiscountCode { Code = "FLAT500", Description = "Rs 500 off orders of Rs 5,000 or more", Type = DiscountType.FixedAmount, Value = 500, MinimumOrderAmount = 5000 },
            new DiscountCode { Code = "EXPIRED", Description = "Sample expired code", Type = DiscountType.Percentage, Value = 20, EndsAt = DateTime.UtcNow.AddDays(-1) });
        await context.SaveChangesAsync();
        logger.LogInformation("Sample discount codes added: WELCOME10, FLAT500, EXPIRED");
    }
}
