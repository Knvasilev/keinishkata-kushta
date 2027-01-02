using System.Security.Claims;
using KeinishkataKushta.Data;
using KeinishkataKushta.Data.Entities;
using KeinishkataKushta.Infrastructure;
using KeinishkataKushta.Web.Areas.Admin;
using KeinishkataKushta.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

// Loopback-only browser fixture. No Program.Main, real settings, SQL Server or
// persistent uploads. Even accidental mutations affect only these disposable data.
internal static class AdminResponsivePreview
{
    public static async Task Run(string[] args)
    {
        var rootIndex = Array.IndexOf(args, "--contentRoot");
        if (rootIndex < 0 || rootIndex + 1 >= args.Length)
            throw new ArgumentException("Supply --contentRoot pointing to the Web project.");
        var assetRoot = Path.Combine(Path.GetFullPath(args[rootIndex + 1]), "wwwroot");
        var temporaryRoot = Directory.CreateTempSubdirectory("kk-admin-responsive-");
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        try
        {
            var webRoot = Directory.CreateDirectory(Path.Combine(temporaryRoot.FullName, "wwwroot"));
            var keys = Directory.CreateDirectory(Path.Combine(temporaryRoot.FullName, "keys"));
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                Args = [],
                ApplicationName = typeof(AccountController).Assembly.FullName,
                EnvironmentName = Environments.Development,
                ContentRootPath = temporaryRoot.FullName,
                WebRootPath = webRoot.FullName
            });
            builder.WebHost.UseUrls("http://127.0.0.1:5193");
            builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
            builder.Services.AddDataProtection().PersistKeysToFileSystem(keys).UseEphemeralDataProtectionProvider();
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
            builder.Services.AddScoped<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
            builder.Services.AddControllersWithViews().AddAdminLocalization();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.Cookie.Name = ".KKResponsivePreview.Auth";
                options.LoginPath = "/Admin/Account/Login";
                options.AccessDeniedPath = "/Admin/Account/AccessDenied";
            });
            builder.Services.AddAuthorization(options => options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin")));
            await using var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                await db.Database.EnsureCreatedAsync();
                await Seed(db, webRoot.FullName);
            }

            foreach (var folder in new[] { "css", "js", "lib" })
            {
                var provider = new PhysicalFileProvider(Path.Combine(assetRoot, folder));
                app.Lifetime.ApplicationStopped.Register(provider.Dispose);
                app.UseStaticFiles(new StaticFileOptions { FileProvider = provider, RequestPath = "/" + folder });
            }
            app.UseStaticFiles(); // Only the disposable fixture web root.
            app.UseRouting();
            app.UseAdminLocalization();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapGet("/fixture/session", async (HttpContext context, string? culture, bool? signedOut) =>
            {
                if (signedOut == true)
                    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                else
                    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(new ClaimsIdentity(new[] {
                            new Claim(ClaimTypes.Name, "fixture-administrator-with-a-long-name"),
                            new Claim(ClaimTypes.Role, "Admin")
                        }, CookieAuthenticationDefaults.AuthenticationScheme)));
                context.Response.Cookies.Append(AdminLocalization.CookieName, AdminLocalization.Normalize(culture));
                return Results.Redirect(signedOut == true ? "/Admin/Account/Login" : "/Admin/ContactMessages");
            });
            app.MapControllerRoute("areas", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
            app.MapDefaultControllerRoute();
            await app.RunAsync();
        }
        finally
        {
            // Directory.CreateTempSubdirectory supplies a unique fixture-owned path.
            temporaryRoot.Delete(recursive: true);
        }
    }

    private static async Task Seed(AppDbContext db, string root)
    {
        db.ContactMessages.AddRange(
            new ContactMessage { Name = "Примерен посетител с много дълго име и фамилия", Email = "long-" + new string('a', 65) + "@example.test",
                Phone = "+359 88 000 0000", Message = "Тестово съобщение.\n" + new string('x', 180), CreatedUtc = new DateTime(2026, 12, 21, 14, 30, 0, DateTimeKind.Utc) },
            new ContactMessage { Name = "Example visitor", Email = "visitor@example.test", Message = "Synthetic message", CreatedUtc = new DateTime(2026, 7, 2, 14, 30, 0, DateTimeKind.Utc), IsProcessed = true });
        var room = new Room { Name = "Просторен апартамент с две отделни спални и тераса", Slug = "apartment-" + new string('a', 70),
            Description = "Synthetic room", Capacity = 5, PricePerNight = 123.45m, IsPublished = true };
        db.Rooms.AddRange(room, new Room { Name = "Double room", Slug = "double-room", Description = "Synthetic room", Capacity = 2, PricePerNight = 60 });
        await db.SaveChangesAsync();
        const string image = "<svg xmlns='http://www.w3.org/2000/svg' width='500' height='300'><rect width='500' height='300' fill='#d4ddc9'/><rect x='25' y='25' width='450' height='250' fill='#94aa87'/><path d='M25 210L150 80L250 190L330 120L475 260H25Z' fill='#647e59'/></svg>";
        foreach (var folder in new[] { $"rooms/{room.Id}", "property" })
        {
            var directory = Directory.CreateDirectory(Path.Combine(root, "uploads", folder));
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "fixture.svg"), image);
        }
        db.GalleryImages.AddRange(new GalleryImage { RoomId = room.Id, FileName = "fixture.svg", IsCover = true, SortOrder = 1 },
            new GalleryImage { FileName = "fixture.svg", SortOrder = 1, Caption = "Synthetic image" });
        await db.SaveChangesAsync();
        var today = AvailabilityCalendar.Today();
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO AvailabilityBlocks (Arrival, Departure, Kind, RoomsUsed, Version) VALUES ({today.AddDays(1)}, {today.AddDays(3)}, {0}, {"Цялата къща – две семейства с деца"}, {new byte[8]})");
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO AvailabilityBlocks (Arrival, Departure, Kind, RoomsUsed, Version) VALUES ({today.AddDays(5)}, {today.AddDays(6)}, {1}, {"Whole property"}, {new byte[8]})");
    }
}
