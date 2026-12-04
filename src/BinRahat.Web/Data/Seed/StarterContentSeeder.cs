using BinRahat.Web.Models.Entities.Content;
using BinRahat.Web.Models.Entities.Settings;
using BinRahat.Web.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BinRahat.Web.Data.Seed;

/// <summary>
/// Starter text for About, the policies, the FAQ and the journal, plus placeholder contact details and
/// social links. Everything is editable in the admin; this only fills what is still empty, so it never
/// overwrites the store's own words. Replace the placeholders (marked "placeholder") before going live.
/// </summary>
public static class StarterContentSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        await SeedPagesAsync(context);
        await SeedFaqAsync(context);
        await SeedJournalAsync(context);
        await SeedContactPlaceholdersAsync(context);
        logger.LogInformation("Starter content checked");
    }

    private static async Task SeedPagesAsync(ApplicationDbContext context)
    {
        var existing = await context.ContentPages.IgnoreQueryFilters().Select(p => p.Slug).ToListAsync();
        var pages = new (string Slug, string Title, ContentPageType Type, string Meta, string Content)[]
        {
            ("about", "About Bin Rahat", ContentPageType.General,
                "Bin Rahat makes considered clothing, watches and leather goods, made to be worn for years.",
                """
                <p>Bin Rahat began with a simple idea: buy fewer things, and choose them well. We make and source clothing, watches and leather goods that look as good in ten years as they do today.</p>
                <h2>What we believe</h2>
                <p>Good things are made slowly. We work with tailors, leather workers and watchmakers who care about the details you notice every day: a collar that keeps its shape, a strap that softens with wear, a dial that is easy to read in the evening light.</p>
                <ul>
                <li><b>Materials first.</b> Natural fabrics, full-grain leather and dependable movements.</li>
                <li><b>Honest prices.</b> No inflated "sales": the price you see is fair from day one.</li>
                <li><b>Made to last.</b> We would rather you wear one piece for years than replace it every season.</li>
                </ul>
                <h2>Shopping with us</h2>
                <p>We deliver across Pakistan and you can pay cash on delivery, by JazzCash or by Easypaisa. If something isn't right, our returns are simple and our team is a message away.</p>
                <p>Thank you for being here. We hope you find something you will keep for a long time.</p>
                """),
            ("shipping", "Shipping and delivery", ContentPageType.Policy,
                "Delivery times, charges and cash on delivery for Bin Rahat orders across Pakistan.",
                """
                <p>We deliver to every city in Pakistan through trusted courier partners.</p>
                <h2>Delivery times</h2>
                <ul>
                <li><b>Major cities</b> (Lahore, Karachi, Islamabad, Rawalpindi): 2 to 4 working days.</li>
                <li><b>Other cities and towns</b>: 3 to 6 working days.</li>
                </ul>
                <p>Orders placed before 2 pm on a working day are usually dispatched the same day. You'll get a text message and an email with the courier's tracking number when your order ships.</p>
                <h2>Delivery charges</h2>
                <p>A flat delivery fee applies to each order, and delivery is free on larger orders. The exact amounts are shown in your cart before you pay.</p>
                <h2>Cash on delivery</h2>
                <p>Cash on delivery is available everywhere we deliver. To confirm a cash on delivery order we send a short code to your mobile number; please keep the exact amount ready for the courier.</p>
                <h2>Track your order</h2>
                <p>Use <a href="/track-order">Track your order</a> with your order number and mobile number at any time.</p>
                """),
            ("returns", "Returns and exchanges", ContentPageType.Policy,
                "How to return or exchange a Bin Rahat order: 7 days, unworn, with tags and packaging.",
                """
                <p>If something isn't right, you can return or exchange it within <b>7 days</b> of delivery.</p>
                <h2>What can be returned</h2>
                <ul>
                <li>Items that are unworn, unwashed and unused, with all tags attached.</li>
                <li>Items in their original packaging, including watch boxes and warranty cards.</li>
                </ul>
                <p>For hygiene reasons, fragrance, underwear and items marked "final sale" cannot be returned unless they arrive damaged.</p>
                <h2>How to return</h2>
                <ol>
                <li><a href="/contact">Contact us</a> with your order number and the item you want to return or exchange.</li>
                <li>We'll arrange a courier pickup or share the return address.</li>
                <li>Once we receive and check the item, we'll send the exchange or refund your payment within 5 working days.</li>
                </ol>
                <h2>Damaged or wrong item?</h2>
                <p>Please tell us within 48 hours of delivery with a photo, and we'll replace it at no cost to you.</p>
                """),
            ("privacy", "Privacy policy", ContentPageType.Policy,
                "How Bin Rahat collects, uses and protects your personal information.",
                """
                <p>This policy explains what information we collect when you use our store and how we use it. We keep it short and plain.</p>
                <h2>What we collect</h2>
                <ul>
                <li>Your name, mobile number, email and delivery address when you place an order or create an account.</li>
                <li>Your order history, wishlist and saved addresses if you have an account.</li>
                <li>Basic technical information (such as your browser) needed to run the site securely.</li>
                </ul>
                <h2>How we use it</h2>
                <p>To deliver your orders, send order updates by email and text message, answer your questions and, only if you subscribe, send news and offers. You can unsubscribe at any time.</p>
                <h2>Payments</h2>
                <p>Online payments are processed by JazzCash and Easypaisa. We never see or store your card, wallet PIN or banking passwords.</p>
                <h2>Sharing</h2>
                <p>We share your details only with the couriers and payment providers needed to complete your order. We never sell your information.</p>
                <h2>Your choices</h2>
                <p>You can view and update your details in your account, or <a href="/contact">contact us</a> to ask for a copy of your data or to close your account.</p>
                """),
            ("terms", "Terms of service", ContentPageType.Policy,
                "The terms that apply when you shop at Bin Rahat.",
                """
                <p>By using this website and placing an order, you agree to these terms.</p>
                <h2>Orders and prices</h2>
                <p>All prices are in Pakistani rupees (PKR) and include applicable taxes. We may cancel an order if an item is out of stock or a price was shown in error; if you have already paid, we'll refund you in full.</p>
                <h2>Cash on delivery</h2>
                <p>Cash on delivery orders must be confirmed with the code sent to your mobile number. Unconfirmed orders are cancelled automatically after 24 hours.</p>
                <h2>Product information</h2>
                <p>We describe and photograph our products as accurately as we can. Colours may look slightly different on different screens.</p>
                <h2>Returns</h2>
                <p>Returns and exchanges follow our <a href="/pages/returns">returns policy</a>.</p>
                <h2>Contact</h2>
                <p>Questions about these terms? <a href="/contact">Contact us</a>.</p>
                """)
        };

        foreach (var page in pages.Where(p => !existing.Contains(p.Slug)))
        {
            context.ContentPages.Add(new ContentPage
            {
                Slug = page.Slug,
                Title = page.Title,
                PageType = page.Type,
                MetaDescription = page.Meta,
                Content = Clean(page.Content)
            });
        }
        await context.SaveChangesAsync();
    }

    private static async Task SeedFaqAsync(ApplicationDbContext context)
    {
        if (await context.FaqItems.IgnoreQueryFilters().AnyAsync(f => f.IsActive)) return;

        var faqs = new (string Group, string Question, string Answer)[]
        {
            ("Orders and delivery", "How long does delivery take?", "Usually 2 to 4 working days in major cities and 3 to 6 working days elsewhere in Pakistan. You'll get a tracking number by text message and email when your order ships."),
            ("Orders and delivery", "How much is delivery?", "A small flat fee per order, and free delivery on larger orders. The exact amounts are shown in your cart before you pay."),
            ("Orders and delivery", "How do I track my order?", "Go to Track your order and enter your order number and the mobile number you used at checkout. If you have an account, your orders are also under My account."),
            ("Payment", "Can I pay cash on delivery?", "Yes, everywhere we deliver. We text you a short code to confirm the order, then you pay the courier when it arrives."),
            ("Payment", "Which online payments do you accept?", "JazzCash and Easypaisa. You can also start with one of them and switch to cash on delivery if the payment doesn't go through."),
            ("Payment", "Do you have discount codes?", "From time to time. Subscribe to our newsletter at the bottom of any page to hear about them first."),
            ("Returns and exchanges", "Can I return or exchange an item?", "Yes, within 7 days of delivery if it's unworn with its tags and packaging. See our returns policy for the details."),
            ("Returns and exchanges", "What if my item arrives damaged?", "Tell us within 48 hours with a photo and we'll replace it free of charge."),
            ("Products and sizing", "How do I choose my size?", "Each clothing page has a size guide. If you're between sizes, message us with your usual size and we'll help you pick."),
            ("Products and sizing", "Do your watches come with a warranty?", "Yes. Our watches come with a warranty card in the box; keep it safe, along with your order number.")
        };

        var sort = 0;
        foreach (var (group, question, answer) in faqs)
            context.FaqItems.Add(new FaqItem { GroupName = group, Question = question, Answer = answer, SortOrder = sort++ });
        await context.SaveChangesAsync();
    }

    private static async Task SeedJournalAsync(ApplicationDbContext context)
    {
        if (await context.BlogPosts.IgnoreQueryFilters().AnyAsync(p => p.IsActive && p.IsPublished)) return;

        BlogCategory Category(string name, string slug, int sort) =>
            context.BlogCategories.Local.FirstOrDefault(c => c.Slug == slug)
            ?? context.BlogCategories.FirstOrDefault(c => c.Slug == slug)
            ?? context.BlogCategories.Add(new BlogCategory { Name = name, Slug = slug, SortOrder = sort }).Entity;

        var style = Category("Style notes", "style-notes", 0);
        var care = Category("Care guides", "care-guides", 1);
        var now = DateTime.UtcNow;

        context.BlogPosts.AddRange(
            new BlogPost
            {
                Title = "Building a wardrobe that lasts",
                Slug = "building-a-wardrobe-that-lasts",
                BlogCategory = style,
                AuthorName = "Bin Rahat",
                IsPublished = true,
                PublishedAt = now.AddDays(-14),
                Excerpt = "Fewer, better pieces: how to choose clothes you'll still reach for in five years.",
                Content = Clean("""
                    <p>The most useful wardrobes are rarely the biggest. They are built from a handful of pieces that work together and are made well enough to wear often.</p>
                    <h2>Start with the everyday</h2>
                    <p>Look at what you actually wear in a normal week. A good white shirt, well-cut trousers in a neutral colour and one outer layer will carry you further than a rail of occasion pieces.</p>
                    <h2>Choose the fabric, then the style</h2>
                    <p>Natural fabrics such as cotton, linen and wool breathe in our climate and age gracefully. Feel the weight: a fabric with some substance drapes better and lasts longer.</p>
                    <h2>Fit is everything</h2>
                    <p>A simple garment that fits beautifully always looks more expensive than a complicated one that doesn't. Check the shoulders first; sleeves and hems are easy to adjust.</p>
                    <blockquote>Buy less, choose well, make it last.</blockquote>
                    """)
            },
            new BlogPost
            {
                Title = "How to care for a leather wallet",
                Slug = "how-to-care-for-a-leather-wallet",
                BlogCategory = care,
                AuthorName = "Bin Rahat",
                IsPublished = true,
                PublishedAt = now.AddDays(-7),
                Excerpt = "Five minutes every few months keeps full-grain leather supple for years.",
                Content = Clean("""
                    <p>Full-grain leather is tough, but a little care keeps it supple and helps it develop a rich patina.</p>
                    <h2>Keep it clean</h2>
                    <p>Wipe your wallet with a soft, dry cloth every few weeks to remove dust. For marks, use a barely damp cloth and let it dry naturally, away from direct sun.</p>
                    <h2>Condition a few times a year</h2>
                    <p>Apply a small amount of leather conditioner with a cloth, work it in with circular movements and buff off the excess after ten minutes.</p>
                    <h2>Don't overfill it</h2>
                    <p>Too many cards stretch the pockets for good. Carry what you need and the wallet will keep its shape.</p>
                    """)
            },
            new BlogPost
            {
                Title = "Choosing your first automatic watch",
                Slug = "choosing-your-first-automatic-watch",
                BlogCategory = style,
                AuthorName = "Bin Rahat",
                IsPublished = true,
                PublishedAt = now.AddDays(-2),
                Excerpt = "Automatic or quartz, case size, straps and water resistance, explained simply.",
                Content = Clean("""
                    <p>An automatic watch winds itself as you move. There is no battery, just a small rotor and a lot of craftsmanship, which is a big part of the charm.</p>
                    <h2>Case size</h2>
                    <p>For most wrists, 38 to 41 mm is the comfortable range. Lay the watch on your wrist: the lugs shouldn't hang over the edges.</p>
                    <h2>Leather or steel?</h2>
                    <p>A leather strap is lighter and dressier; a steel bracelet is more versatile and handles the heat better. Many people own both.</p>
                    <h2>Water resistance</h2>
                    <p>30 m means splash-proof, 50 m is fine for washing hands and rain, and 100 m or more is for swimming.</p>
                    <h2>Keep it running</h2>
                    <p>If you don't wear it for a day or two it may stop. Give the crown a few gentle turns to wind it, then set the time.</p>
                    """)
            });
        await context.SaveChangesAsync();
    }

    /// <summary>Placeholder contact details and social links, only where the store has not set its own.</summary>
    private static async Task SeedContactPlaceholdersAsync(ApplicationDbContext context)
    {
        var placeholders = new Dictionary<string, string>
        {
            [StoreSettingKeys.ContactPhone] = "042 0000 0000",
            [StoreSettingKeys.ContactEmail] = "hello@binrahat.pk",
            [StoreSettingKeys.ContactWhatsApp] = "0300 0000000",
            [StoreSettingKeys.ContactCity] = "Lahore",
            [StoreSettingKeys.SocialInstagram] = "https://www.instagram.com/binrahat",
            [StoreSettingKeys.SocialFacebook] = "https://www.facebook.com/binrahat",
            [StoreSettingKeys.SocialTikTok] = "https://www.tiktok.com/@binrahat"
        };

        var settings = await context.StoreSettings.Where(s => placeholders.Keys.Contains(s.Key)).ToListAsync();
        foreach (var setting in settings.Where(s => string.IsNullOrWhiteSpace(s.Value) && !(s.Description ?? "").Contains("placeholder")))
        {
            setting.Value = placeholders[setting.Key];
            setting.Description = (setting.Description ?? setting.Key) + " (placeholder: replace with your own)";
        }
        await context.SaveChangesAsync();
    }

    /// <summary>Removes the indentation of the raw string literals.</summary>
    private static string Clean(string html) =>
        string.Join("\n", html.Split('\n').Select(l => l.Trim())).Trim();
}
