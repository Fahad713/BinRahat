using BinRahat.Web.Models.Entities.Catalog;
using BinRahat.Web.Models.Entities.Content;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Data.Seed;

/// <summary>
/// Sample products, brands, reviews, hero slides and testimonials so the storefront can be tried
/// before real products are added. Runs only when "Seed:SampleCatalog" is true (Development) and
/// only into an empty catalogue. Photos are placeholder artwork in wwwroot/images/sample.
/// </summary>
public static class SampleCatalogSeeder
{
    private const string Img = "/images/sample/";

    private static readonly Dictionary<string, string> Colours = new()
    {
        ["Black"] = "#222222", ["Brown"] = "#7A5B3E", ["Tan"] = "#A8784A", ["Sand"] = "#D9C7A7", ["Ivory"] = "#F4F0E6",
        ["Navy"] = "#34465A", ["Olive"] = "#5D6B4B", ["Steel"] = "#B8B4AD", ["Maroon"] = "#7A3B3B", ["Gold"] = "#B38F55",
        ["Sky"] = "#8FA4BC", ["Charcoal"] = "#4A4540"
    };

    private sealed record Spec(
        string Slug, string Name, string Category, string? Brand, decimal Price, decimal? Was,
        bool Featured, bool New, string Short, string[]? ColourValues = null, string[]? SizeValues = null,
        string SizeName = "Size", int StockSeed = 7, string[]? SoldOut = null);

    private static readonly Spec[] Products =
    [
        // Watches
        new("heritage-chronograph", "Heritage Chronograph", "watches-chronograph", "indus-time", 42900, 48500, true, false,
            "A 40 mm chronograph with a sunburst dial, sapphire crystal and a hand-stitched leather strap.",
            ["Brown", "Black", "Steel"], ["S", "M", "L", "XL"], "Strap size", 3, ["XL"]),
        new("automatic-field-watch", "Automatic Field Watch", "watches-automatic", "indus-time", 36000, null, true, true,
            "A clean 38 mm field watch with a self-winding movement and a luminous dial for day and night.",
            ["Olive", "Black"], null, StockSeed: 6),
        new("moonphase-dress-watch", "Moonphase Dress Watch", "watches-dress-watches", "maison-rahat", 54000, null, false, true,
            "A slim dress watch with a moonphase window, polished case and a black alligator-grain strap.", StockSeed: 2),
        new("steel-mesh-strap", "Steel Mesh Strap", "watches-straps", "indus-time", 2900, null, false, false,
            "A fine Milanese mesh strap in brushed steel with a quick-release spring bar. 20 mm.", ["Steel", "Black"], StockSeed: 12),
        new("leather-watch-strap", "Leather Watch Strap", "watches-straps", "lahore-leather-co", 2400, 2900, false, false,
            "Full-grain leather strap, hand-stitched, with a brushed steel buckle. 20 mm.", ["Brown", "Black", "Tan"], StockSeed: 9),

        // Men
        new("linen-overshirt", "Linen Overshirt", "men-shirts-and-tops", "karachi-tailors", 6450, null, true, true,
            "A relaxed overshirt in washed linen with horn-effect buttons, made for long summer days.",
            ["Ivory", "Sand", "Navy"], ["S", "M", "L", "XL"], StockSeed: 8),
        new("cotton-oxford-shirt", "Cotton Oxford Shirt", "men-shirts-and-tops", "karachi-tailors", 4950, null, false, false,
            "A button-down oxford shirt in soft brushed cotton. A wardrobe staple.",
            ["Sky", "Ivory"], ["S", "M", "L", "XL"], StockSeed: 0),
        new("merino-crew-knit", "Merino Crew Knit", "men-shirts-and-tops", "karachi-tailors", 7200, null, false, false,
            "A fine-gauge merino wool crew neck that layers neatly over a shirt.",
            ["Sand", "Olive", "Navy"], ["S", "M", "L", "XL", "XXL"], StockSeed: 5),
        new("pleated-wool-trousers", "Pleated Wool Trousers", "men-trousers", "karachi-tailors", 8900, null, true, false,
            "Single-pleat trousers in a wool blend with a tapered leg and side adjusters.",
            ["Charcoal", "Black", "Olive"], ["30", "32", "34", "36"], "Waist", 6),
        new("waxed-field-jacket", "Waxed Field Jacket", "men-outerwear", "maison-rahat", 14500, 16900, false, true,
            "A waxed cotton jacket with a corduroy collar and four patch pockets.", ["Olive", "Navy"], ["M", "L", "XL"], StockSeed: 4),
        new("suede-loafers", "Suede Loafers", "men-footwear", "lahore-leather-co", 12500, null, true, false,
            "Unlined suede penny loafers on a flexible leather sole.", ["Tan", "Brown"], ["40", "41", "42", "43", "44"], StockSeed: 5),

        // Women
        new("cotton-lawn-kurta", "Cotton Lawn Kurta", "women-kurtas", "noor-textiles", 5800, null, true, true,
            "A breathable lawn kurta with tonal thread work at the neckline and hem.",
            ["Ivory", "Sky", "Maroon"], ["XS", "S", "M", "L"], StockSeed: 7),
        new("embroidered-silk-shawl", "Embroidered Silk Shawl", "women-shawls", "noor-textiles", 11900, 14000, true, false,
            "A pure silk shawl with hand-finished embroidery and a fine fringed edge.", ["Maroon", "Navy"], StockSeed: 3),
        new("pashmina-wrap", "Pashmina Wrap", "women-shawls", "noor-textiles", 9500, null, false, false,
            "A soft, warm pashmina-blend wrap that drapes beautifully.", ["Sand", "Charcoal", "Ivory"], StockSeed: 6),
        new("printed-maxi-dress", "Printed Maxi Dress", "women-dresses", "noor-textiles", 7800, null, false, true,
            "A flowing printed maxi dress with a gathered waist and three-quarter sleeves.",
            ["Navy", "Maroon"], ["XS", "S", "M", "L", "XL"], StockSeed: 4),
        new("khussa-flats", "Embroidered Khussa Flats", "women-footwear", "lahore-leather-co", 3600, 4200, false, false,
            "Hand-embroidered leather khussas with a cushioned insole.", ["Gold", "Maroon"], ["36", "37", "38", "39", "40"], StockSeed: 5),

        // Accessories
        new("classic-leather-belt", "Classic Leather Belt", "accessories-belts", "lahore-leather-co", 3950, 4800, true, false,
            "A 35 mm full-grain leather belt with a solid brass buckle.", ["Brown", "Black"], ["32", "34", "36", "38"], StockSeed: 8),
        new("reversible-dress-belt", "Reversible Dress Belt", "accessories-belts", "lahore-leather-co", 4500, null, false, false,
            "Black on one side, brown on the other, with a rotating steel buckle.", null, ["32", "34", "36", "38"], StockSeed: 6),
        new("full-grain-card-holder", "Full-grain Card Holder", "accessories-leather-goods", "lahore-leather-co", 3200, null, true, true,
            "A slim card holder with four slots and a central pocket, edge-painted by hand.", ["Brown", "Tan", "Black"], StockSeed: 10),
        new("bifold-leather-wallet", "Bifold Leather Wallet", "accessories-leather-goods", "lahore-leather-co", 4800, null, false, false,
            "A classic bifold with eight card slots and a full-length note pocket.", ["Brown", "Black"], StockSeed: 7),
        new("leather-weekender", "Leather Weekender", "accessories-leather-goods", "maison-rahat", 18500, 21500, true, false,
            "A roomy weekend bag in vegetable-tanned leather with brass hardware.", ["Brown"], StockSeed: 2),
        new("leather-watch-roll", "Leather Watch Roll", "accessories-leather-goods", "lahore-leather-co", 5400, null, false, false,
            "Keeps three watches safe on the move, lined in soft suede.", ["Brown", "Black"], StockSeed: 6),
        new("oud-eau-de-parfum", "Oud Eau de Parfum", "accessories-fragrance", "attar-house", 6500, null, true, true,
            "A warm, smoky oud with rose and amber. Long-lasting.", null, ["50 ml", "100 ml"], StockSeed: 9),
        new("amber-musk-attar", "Amber Musk Attar", "accessories-fragrance", "attar-house", 2800, null, false, false,
            "A concentrated alcohol-free attar of amber and white musk.", null, ["6 ml", "12 ml"], StockSeed: 11),
        new("watch-and-wallet-gift-set", "Watch and Wallet Gift Set", "accessories-gift-sets", "maison-rahat", 39500, 44000, false, false,
            "The Automatic Field Watch with a matching bifold wallet, in a gift box.", StockSeed: 3)
    ];

    private static readonly (string Slug, string Name, string Description)[] Brands =
    [
        ("maison-rahat", "Maison Rahat", "Our own label"),
        ("indus-time", "Indus Time", "Watches"),
        ("lahore-leather-co", "Lahore Leather Co.", "Leather goods"),
        ("karachi-tailors", "Karachi Tailors", "Menswear"),
        ("noor-textiles", "Noor Textiles", "Womenswear"),
        ("attar-house", "Attar House", "Fragrance")
    ];

    private static readonly (string Name, string City, int Rating, string Quote)[] SampleReviews =
    [
        ("Ahmed R.", "Lahore", 5, "Arrived beautifully packed and looks even better in person. Delivery took two days."),
        ("Sana K.", "Karachi", 5, "Paid cash on delivery with no fuss. The quality is exactly as described."),
        ("Bilal H.", "Islamabad", 4, "Lovely finish and well made. Sizing runs very slightly large, so check the guide."),
        ("Ayesha M.", "Faisalabad", 5, "Bought it as a gift and it was a big hit. Will order again."),
        ("Usman T.", "Multan", 4, "Good value for the quality. Customer service answered my questions quickly.")
    ];

    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Products.AnyAsync()) return;

        var categories = await context.Categories.ToDictionaryAsync(c => c.Slug);
        if (categories.Count == 0) return;

        // Category tiles for the shop page.
        foreach (var (slug, image) in new[] { ("men", "category-men"), ("women", "category-women"), ("watches", "category-watches"), ("accessories", "category-accessories") })
        {
            if (categories.TryGetValue(slug, out var category) && category.ImageUrl is null) category.ImageUrl = $"{Img}{image}.svg";
        }

        var brands = Brands.Select((b, i) => new Brand
        {
            Name = b.Name, Slug = b.Slug, Description = b.Description, LogoUrl = $"{Img}brand-{b.Slug}.svg", SortOrder = i, ShowOnHome = true
        }).ToDictionary(b => b.Slug);
        context.Brands.AddRange(brands.Values);

        var created = DateTime.UtcNow.AddDays(-Products.Length);
        var reviewIndex = 0;
        foreach (var (spec, index) in Products.Select((s, i) => (s, i)))
        {
            if (!categories.TryGetValue(spec.Category, out var category))
            {
                logger.LogWarning("Sample product {Slug} skipped: category {Category} not found", spec.Slug, spec.Category);
                continue;
            }

            var product = new Product
            {
                Name = spec.Name,
                Slug = spec.Slug,
                Sku = $"BR-{index + 1:000}",
                ShortDescription = spec.Short,
                Description = $"<p>{spec.Short}</p><p>Sample product for trying the store. Replace it with your own products, photos and details from the admin.</p>",
                Category = category,
                Brand = spec.Brand is null ? null : brands[spec.Brand],
                Price = spec.Price,
                CompareAtPrice = spec.Was,
                IsFeatured = spec.Featured,
                IsNewArrival = spec.New,
                IsPublished = true,
                MetaDescription = spec.Short
            };

            product.Images.Add(new ProductImage { Url = $"{Img}{spec.Slug}-1.svg", AltText = spec.Name, SortOrder = 0, IsPrimary = true });
            product.Images.Add(new ProductImage { Url = $"{Img}{spec.Slug}-2.svg", AltText = $"{spec.Name}, detail", SortOrder = 1 });

            AddOptionsAndVariants(product, spec, index);
            context.Products.Add(product);

            // Approved sample reviews on about half the products.
            if (index % 2 == 0)
            {
                var count = 2 + index % 3;
                for (var r = 0; r < count; r++)
                {
                    var sample = SampleReviews[reviewIndex++ % SampleReviews.Length];
                    product.Reviews.Add(new Review
                    {
                        ReviewerName = sample.Name,
                        Rating = sample.Rating,
                        Title = sample.Rating == 5 ? "Excellent quality" : "Very good",
                        Body = sample.Quote,
                        IsApproved = true,
                        IsVerifiedPurchase = true
                    });
                }
                product.ReviewCount = product.Reviews.Count;
                product.AverageRating = Math.Round((decimal)product.Reviews.Average(x => x.Rating), 2);
            }
        }

        await context.SaveChangesAsync();

        // Spread creation dates so "Newest" has an order to sort by.
        var all = await context.Products.OrderBy(p => p.Id).ToListAsync();
        for (var i = 0; i < all.Count; i++) all[i].CreatedAt = created.AddDays(i);
        await context.SaveChangesAsync();

        await SeedHomeContentAsync(context);
        logger.LogInformation("Sample catalogue added: {Count} products", all.Count);
    }

    private static void AddOptionsAndVariants(Product product, Spec spec, int index)
    {
        var axes = new List<(ProductOption Option, List<ProductOptionValue> Values)>();
        var sort = 0;

        if (spec.ColourValues is { Length: > 0 })
        {
            var option = new ProductOption { Name = "Colour", SortOrder = sort++ };
            var values = spec.ColourValues.Select((c, i) => new ProductOptionValue { Value = c, ColorHex = Colours.GetValueOrDefault(c), SortOrder = i }).ToList();
            values.ForEach(option.Values.Add);
            axes.Add((option, values));
        }

        if (spec.SizeValues is { Length: > 0 })
        {
            // The filter reads "Size"; waist and strap sizes are still sizes for filtering.
            var option = new ProductOption { Name = "Size", SortOrder = sort };
            var values = spec.SizeValues.Select((s, i) => new ProductOptionValue { Value = s, SortOrder = i }).ToList();
            values.ForEach(option.Values.Add);
            axes.Add((option, values));
        }

        axes.ForEach(a => product.Options.Add(a.Option));

        if (axes.Count == 0)
        {
            product.Variants.Add(new ProductVariant { Sku = product.Sku, Title = "Default", StockQuantity = spec.StockSeed, IsDefault = true });
            return;
        }

        // Every combination of the option values becomes a variant.
        IEnumerable<List<ProductOptionValue>> combos = [[]];
        foreach (var (_, values) in axes)
            combos = combos.SelectMany(c => values.Select(v => new List<ProductOptionValue>(c) { v }));

        var n = 0;
        foreach (var combo in combos)
        {
            var soldOut = spec.SoldOut is not null && combo.Any(v => spec.SoldOut.Contains(v.Value));
            // A predictable spread: mostly in stock, some low, the odd one sold out.
            var stock = spec.StockSeed == 0 || soldOut ? 0 : Math.Max(0, spec.StockSeed + ((index + n) % 5) - 2);
            var variant = new ProductVariant
            {
                Sku = $"{product.Sku}-{string.Join("-", combo.Select(v => new string(v.Value.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant()))}",
                Title = string.Join(" / ", combo.Select(v => v.Value)),
                StockQuantity = stock,
                IsDefault = n == 0
            };
            if (axes[0].Option.Name == "Colour" && axes[0].Values.IndexOf(combo[0]) == 1)
                variant.Image = product.Images.ElementAt(1); // second colour shows the second photo
            foreach (var value in combo) variant.OptionValues.Add(new ProductVariantOptionValue { ProductOptionValue = value });
            product.Variants.Add(variant);
            n++;
        }
    }

    private static async Task SeedHomeContentAsync(ApplicationDbContext context)
    {
        if (!await context.HeroSlides.AnyAsync())
        {
            context.HeroSlides.AddRange(
                new HeroSlide
                {
                    Eyebrow = "New season", HeadingFilled = "Luxury watches", HeadingOutlined = "Timeless pieces",
                    Body = "Automatic and chronograph watches, chosen for craft and character.",
                    ImageUrl = $"{Img}hero-watches.svg", ImageAlt = "A chronograph watch on a dark background",
                    ButtonText = "Shop watches", ButtonUrl = "/shop/watches", SortOrder = 0
                },
                new HeroSlide
                {
                    Eyebrow = "Summer edit", HeadingFilled = "Tailored linen", HeadingOutlined = "Made for heat",
                    Body = "Breathable shirts and trousers cut for long summer days.",
                    ImageUrl = $"{Img}hero-linen.svg", ImageAlt = "A linen overshirt",
                    ButtonText = "Shop clothing", ButtonUrl = "/shop/men", SortOrder = 1
                },
                new HeroSlide
                {
                    Eyebrow = "Leather goods", HeadingFilled = "Crafted by hand", HeadingOutlined = "Built to last",
                    Body = "Belts, wallets and bags in full-grain leather.",
                    ImageUrl = $"{Img}hero-leather.svg", ImageAlt = "A leather weekend bag",
                    ButtonText = "Shop leather", ButtonUrl = "/shop/accessories", SortOrder = 2
                });
        }

        if (!await context.Testimonials.AnyAsync())
        {
            context.Testimonials.AddRange(SampleReviews.Select((r, i) => new Testimonial
            {
                CustomerName = r.Name, Location = r.City, Rating = r.Rating, Quote = r.Quote, SortOrder = i
            }).Append(new Testimonial
            {
                CustomerName = "Hira S.", Location = "Peshawar", Rating = 5, SortOrder = 9,
                Quote = "The shawl is even softer than I expected and the embroidery is so fine. Gorgeous."
            }));
        }

        await context.SaveChangesAsync();
    }
}
