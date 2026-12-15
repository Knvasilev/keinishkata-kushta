using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using KeinishkataKushta.Data;
using KeinishkataKushta.Data.Entities;
using KeinishkataKushta.Infrastructure;
using KeinishkataKushta.Web.Areas.Admin;
using KeinishkataKushta.Web.Areas.Admin.Controllers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using SetCookieHeaderValue = Microsoft.Net.Http.Headers.SetCookieHeaderValue;

internal static class AdminLocalizationChecks
{
    public static async Task Preferences()
    {
        await using var fixture = await Fixture.Create();
        var login = await fixture.Get("/Admin/Room");
        Check(login.Status == 302 && login.Location.StartsWith("/Admin/Account/Login"), "Anonymous admin access is challenged.");

        await fixture.Get("/Language/Set?lang=en&returnUrl=%2F");
        var page = await fixture.Get(login.Location + "&lang=en");
        Check(page.Language == "bg-BG" && page.Html.Contains("Вход в администрацията")
            && page.Html.Contains("lang=\"bg-BG\""), "Public preference, query and Accept-Language do not change the default admin culture.");

        var destination = login.Location;
        var selection = new Dictionary<string, StringValues> { ["culture"] = "en-GB", ["returnUrl"] = destination };
        Check((await fixture.Post("/Admin/Language/Set", selection)).Status == 400
            && !fixture.Cookies.ContainsKey(AdminLocalization.CookieName), "Preference POST requires antiforgery.");
        Check((await fixture.Get("/Admin/Language/Set")).Status == 405, "Preference changes are POST-only.");

        var changed = await fixture.Post("/Admin/Language/Set", selection, page);
        var cookie = changed.Cookies.Single(item => item.Name == AdminLocalization.CookieName);
        Check(changed.Status == 302 && changed.Location == destination
            && cookie.Value == "en-GB" && cookie.MaxAge == TimeSpan.FromDays(365)
            && cookie.Expires > DateTimeOffset.UtcNow && cookie.Secure && cookie.HttpOnly
            && cookie.SameSite == Microsoft.Net.Http.Headers.SameSiteMode.Lax && cookie.Path == "/", "Persistent cookie and return to the same login destination.");
        Check(fixture.Cookies["kk_lang"] == "en", "Admin switch leaves the public cookie intact.");
        Check((await fixture.Get(destination)).Html.Contains("Log in to administration"), "English persists across navigation.");
        fixture.Cookies.Clear();
        fixture.Cookies[AdminLocalization.CookieName] = cookie.Value.ToString();
        Check((await fixture.Get(destination)).Language == "en-GB", "A new session can restore English from the retained preference alone.");

        await fixture.Get("/Language/Set?lang=bg&returnUrl=%2F");
        Check((await fixture.Get(destination)).Language == "en-GB", "Switching public culture leaves admin English.");
        var contact = await fixture.Get("/Home/Contact");
        Check(contact.Language == "" && contact.Html.Contains("Свържете се с нас")
            && (await fixture.Get("/Home/Contact?lang=en")).Html.Contains("Get in touch"),
            "The public page still resolves its own cookie and query.");

        var englishContact = await fixture.Get("/Home/Contact?lang=en");
        var invalidContact = await fixture.Post("/Home/Contact?lang=en", new()
        {
            ["Name"] = "Example visitor", ["Email"] = "invalid-email", ["Message"] = "Fixture"
        }, englishContact);
        Check(invalidContact.Html.Contains("Enter a valid email address."), "Registering admin validation leaves public validation intact.");

        var englishLogin = await fixture.Get(destination);
        foreach (var unsafeUrl in new[] { "https://example.test", "//example.test", "/Home/Contact", "/Administrator", "/Admin/../Home", "/Admin/%2e%2e/Home" })
        {
            selection["returnUrl"] = unsafeUrl;
            Check((await fixture.Post("/Admin/Language/Set", selection, englishLogin)).Location == "/Admin",
                "Unsafe or public destination returns to the admin dashboard.");
        }

        fixture.Cookies[AdminLocalization.CookieName] = "fr-FR";
        Check((await fixture.Get(destination)).Language == "bg-BG", "Unsupported cookie falls back to Bulgarian.");
        selection["culture"] = "en-US";
        selection["returnUrl"] = "/guest-house/admin/Account/Login?returnUrl=%2Fguest-house%2FAdmin";
        var based = await fixture.Post("/Admin/Language/Set", selection, englishLogin, pathBase: "/guest-house");
        Check(based.Location == selection["returnUrl"] && based.Language == "bg-BG"
            && based.Cookies.Single(item => item.Name == AdminLocalization.CookieName) is { Path.Value: "/guest-house/", Value.Value: "bg-BG" },
            "Invalid submitted culture normalizes to Bulgarian and a same-base admin return is accepted.");
        selection["returnUrl"] = "/Admin/Account/Login";
        Check((await fixture.Post("/Admin/Language/Set", selection, englishLogin, pathBase: "/guest-house")).Location == "/guest-house/Admin",
            "Destination must remain inside the current path base.");
    }

    public static async Task PagesAndForms()
    {
        await using var fixture = await Fixture.Create();
        var setup = await fixture.Get("/Admin/Setup");
        Check(setup.Html.Contains("Създайте администратор") && setup.Html.Contains("data-val-required=\"Въведете потребителско име.\""), "Setup labels and validation attributes are localized.");
        var setupError = await fixture.Post("/Admin/Setup", new() { ["Username"] = "invalid user" }, setup);
        Check(setupError.Html.Contains("Използвайте само латински букви") && setupError.Html.Contains("Въведете парола."), "Setup server validation is localized.");
        await fixture.SignIn();

        foreach (var english in new[] { false, true })
        {
            fixture.Cookies[AdminLocalization.CookieName] = english ? "en-GB" : "bg-BG";
            var slug = english ? "test-en" : "test-bg";
            var dashboard = await fixture.Get("/Admin");
            Check(dashboard.Status == 200 && dashboard.Html.Contains(english ? ">Dashboard</h1>" : ">Табло</h1>"), "Signed-in dashboard renders in the selected language.");
            Check((await fixture.Get("/Admin/Account/AccessDenied")).Html.Contains(english ? "Access denied" : "Нямате достъп"), "Access denied renders in the selected language.");
            var missing = await fixture.Get("/Admin/Room/Edit/0");
            Check(missing.Status == 404 && missing.Html.Contains(english ? "record was not found" : "записът не е намерен"), "Admin missing records retain 404 and get localized feedback.");

            var create = await fixture.Get("/Admin/Room/Create");
            Check(create.Html.Contains(english ? ">Name (Bulgarian)</label>" : ">Име (български)</label>")
                && create.Html.Contains(english ? "data-val-range=\"Enter a price" : "data-val-range=\"Въведете цена")
                && create.Html.Contains("data-val-range-min=\"0.01\"")
                && create.Html.Contains(english ? "data-msg-step=\"Enter a whole number" : "data-msg-step=\"Въведете цял брой")
                && Regex.IsMatch(create.Html, "<input(?=[^>]+name=\"__Invariant\")(?=[^>]+value=\"PricePerNight\")[^>]+>"),
                "Room labels, client rules and the posted invariant price marker are rendered in both cultures.");

            var form = new Dictionary<string, StringValues>
            {
                ["Name"] = "Тестова стая", ["NameEn"] = "Sample room", ["Description"] = "Български текст",
                ["DescriptionEn"] = "English text", ["Slug"] = slug, ["Capacity"] = "3", ["IsPublished"] = "true",
                ["PricePerNight"] = "not-a-price", ["__Invariant"] = new StringValues(new[] { "Capacity", "PricePerNight" })
            };
            var invalid = await fixture.Post("/Admin/Room/Create", form, create);
            Check(invalid.Status == 200 && invalid.Html.Contains(english
                ? "Enter a valid value for Price per night (EUR)." : "Въведете валидна стойност в полето „Цена на нощувка (EUR)“."), "Localized numeric conversion error.");
            form["PricePerNight"] = "0.001";
            Check((await fixture.Post("/Admin/Room/Create", form, create)).Html.Contains(english ? "Enter a price between" : "Въведете цена от"),
                "Decimal range violation is localized.");
            form["PricePerNight"] = "112.35";
            Check((await fixture.Post("/Admin/Room/Create", form, create)).Status == 302, "A decimal price posts through MVC in either culture.");

            using var scope = fixture.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var room = await db.Rooms.AsNoTracking().SingleAsync(item => item.Slug == slug);
            Check(room.PricePerNight == 112.35m && room.Capacity == 3 && room.Name == "Тестова стая"
                && room.NameEn == "Sample room" && room.Description == "Български текст" && room.DescriptionEn == "English text", "Creation preserves price and both content variants.");
            var editPath = $"/Admin/Room/Edit/{room.Id}";
            var edit = await fixture.Get(editPath);
            Check(edit.Html.Contains("value=\"112.35\"") && edit.Html.Contains("English text") && edit.Html.Contains("Български текст"),
                "Edit renders existing data and canonical numeric value.");
            form["Id"] = room.Id.ToString(CultureInfo.InvariantCulture);
            form["PricePerNight"] = "215.90";
            Check((await fixture.Post(editPath, form, edit)).Status == 302
                && (await db.Rooms.AsNoTracking().SingleAsync(item => item.Id == room.Id)).PricePerNight == 215.90m,
                "Editing round-trips the posted decimal.");
            Check((await fixture.Get("/Admin/Room")).Html.Contains(english ? "215.90" : "215,90"), "Price display follows current culture.");
            Check((await fixture.Get($"/Admin/Room/Delete/{room.Id}")).Html.Contains(english ? "Are you sure you want to delete" : "Сигурни ли сте"), "Room deletion confirmation is localized.");

            var property = await fixture.Get("/Admin/Gallery/Property");
            var upload = await fixture.Post("/Admin/Gallery/UploadProperty", new(), property);
            Check(upload.Status == 302 && (await fixture.Get(upload.Location)).Html.Contains(english
                ? "Choose at least one image file." : "Изберете поне един файл със снимка."), "Gallery upload validation survives the redirect.");
            var photo = new GalleryImage { FileName = "fixture.jpg", RoomId = room.Id, Caption = "Надпис", CaptionEn = "Caption" };
            db.GalleryImages.Add(photo);
            await db.SaveChangesAsync();

            var gallery = await fixture.Get($"/Admin/Gallery?roomId={room.Id}");
            Check(gallery.Html.Contains(english ? "Gallery for “Тестова стая”" : "Галерия на стая „Тестова стая“")
                && gallery.Html.Contains(english ? "Photos with updated captions: {0}" : "Снимки с променен надпис: {0}")
                && gallery.Html.Contains(english ? "alt=\"Caption\"" : "alt=\"Надпис\""), "Room gallery and its JavaScript and photo labels render in both languages.");
            var captions = new Dictionary<string, StringValues>
            {
                ["RoomId"] = form["Id"], ["Rows[0].Id"] = photo.Id.ToString(CultureInfo.InvariantCulture),
                ["Rows[0].Caption"] = "Нов надпис", ["Rows[0].OriginalCaption"] = photo.Caption,
                ["Rows[0].CaptionEn"] = photo.CaptionEn, ["Rows[0].OriginalCaptionEn"] = photo.CaptionEn
            };
            var saved = await fixture.Post("/Admin/Gallery/SaveCaptions", captions, gallery);
            Check(saved.Status == 302 && (await fixture.Get(saved.Location)).Html.Contains(english
                ? "Photos with saved captions: 1." : "Снимки със запазени надписи: 1.")
                && (await db.GalleryImages.AsNoTracking().SingleAsync(item => item.Id == photo.Id)).CaptionEn == "Caption",
                "Saving Bulgarian captions preserves English and displays a localized message.");
        }
    }

    public static async Task AvailabilityAndInquiries()
    {
        await using var fixture = await Fixture.Create();
        await fixture.SignIn();
        using var scope = fixture.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var july = new DateTime(2026, 7, 2, 14, 30, 0, DateTimeKind.Utc);
        var january = new DateTime(2026, 1, 2, 14, 30, 0, DateTimeKind.Utc);
        var savedInquiry = new ContactMessage { Name = "Example <visitor>", Email = "test@example.test", Message = "Fixture", CreatedUtc = january };
        db.ContactMessages.AddRange(savedInquiry, new ContactMessage { Name = "Later inquiry", Email = "late@example.test", Message = "Fixture", CreatedUtc = july });
        await db.SaveChangesAsync();

        var arrival = AvailabilityCalendar.Today().AddDays(5);
        var departure = arrival.AddDays(2);
        // SQLite does not generate SQL Server row versions. Seed an existing overlap with a fixture value.
        await db.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO AvailabilityBlocks (Arrival, Departure, Kind, Version) VALUES ({arrival}, {departure}, {(int)AvailabilityBlockKind.Reservation}, {new byte[8]})");

        foreach (var english in new[] { false, true })
        {
            fixture.Cookies[AdminLocalization.CookieName] = english ? "en-GB" : "bg-BG";
            var history = await fixture.Get("/Admin/Availability?history=true", ajax: true);
            Check(history.Language == (english ? "en-GB" : "bg-BG") && history.Html.Contains(english ? "All entries" : "Всички периоди")
                && history.Html.Contains("aria-current=\"page\"") && history.Html.Contains("value=\"/Admin/Availability?history=true\""),
                "Availability list, history tab and retained return destination are localized.");
            var create = await fixture.Get("/Admin/Availability/Create");
            Check(create.Html.Contains($"value=\"{AvailabilityCalendar.Today():yyyy-MM-dd}\"")
                && create.Html.Contains(english ? "value=\"Whole house\"" : "value=\"Цялата къща\""),
                "New entries have localized initial text and a Sofia-local ISO date.");
            var form = new Dictionary<string, StringValues>
            {
                ["Arrival"] = arrival.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["Departure"] = arrival.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), ["Kind"] = "Reservation"
            };
            var invalid = await fixture.Post("/Admin/Availability/Save", form, create);
            Check(invalid.Html.Contains(english ? "Departure must be after arrival." : "Датата на отпътуване трябва да е след датата на пристигане."),
                "Equal days produce date-range feedback in both cultures.");
            form["Departure"] = departure.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var overlap = await fixture.Post("/Admin/Availability/Save", form, create);
            Check(overlap.Html.Contains(english ? "These dates overlap" : "Периодът се застъпва")
                && overlap.Html.Contains("value=\"/Admin/Availability/Create\""), "ISO dates bind and reach the overlap rule, with an appropriate switch destination.");
            form["Arrival"] = "invalid-date";
            Check((await fixture.Post("/Admin/Availability/Save", form, create)).Html.Contains(english
                ? "Enter a valid value for Arrival." : "Въведете валидна стойност в полето „Пристигане“."), "Malformed dates produce localized model-binding feedback.");

            var inbox = await fixture.Get("/Admin/ContactMessages");
            var detailsPath = $"/Admin/ContactMessages/Details/{savedInquiry.Id}";
            var detail = await fixture.Get(detailsPath);
            var expected = new DateTime(2026, 1, 2, 16, 30, 0).ToString("g", CultureInfo.GetCultureInfo(english ? "en-GB" : "bg-BG"));
            Check(inbox.Html.Contains("2026-07-02T17:30:00.0000000+03:00")
                && inbox.Html.IndexOf("Later inquiry", StringComparison.Ordinal) < inbox.Html.IndexOf("Example <visitor>", StringComparison.Ordinal)
                && detail.Html.Contains($"2026-01-02T16:30:00.0000000+02:00\">{expected}</time>")
                && detail.Raw.Contains("Example &lt;visitor&gt;") && detail.Html.Contains(english ? "Delete this inquiry?" : "Да се изтрие ли това запитване?"),
                "Both inquiry views render Sofia time, localized formats and encoded submitted text in chronological order.");
        }

        Check((await db.ContactMessages.AsNoTracking().SingleAsync(item => item.Id == savedInquiry.Id)).CreatedUtc == january,
            "Rendering never modifies UTC storage.");
        var delete = await fixture.Get($"/Admin/ContactMessages/Details/{savedInquiry.Id}");
        var deletePath = $"/Admin/ContactMessages/Delete/{savedInquiry.Id}";
        Check((await fixture.Post(deletePath, new())).Status == 400
            && (await fixture.Post(deletePath, new(), delete)).Status == 302
            && !await db.ContactMessages.AnyAsync(item => item.Id == savedInquiry.Id), "Inquiry deletion still requires antiforgery.");
    }

    public static Task SofiaTransitions()
    {
        var cases = new (DateTime Utc, int Hour, int Offset)[]
        {
            (new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc), 12, 2),
            (new DateTime(2026, 7, 15, 10, 0, 0, DateTimeKind.Utc), 13, 3),
            (new DateTime(2026, 3, 29, 0, 59, 0, DateTimeKind.Utc), 2, 2),
            (new DateTime(2026, 3, 29, 1, 0, 0, DateTimeKind.Utc), 4, 3),
            (new DateTime(2026, 10, 25, 0, 59, 0, DateTimeKind.Utc), 3, 3),
            (new DateTime(2026, 10, 25, 1, 0, 0, DateTimeKind.Utc), 3, 2)
        };
        foreach (var (utc, hour, offset) in cases)
        {
            var local = InquiryTime.InSofia(utc);
            Check(local.Hour == hour && local.Offset == TimeSpan.FromHours(offset)
                && local.UtcDateTime == utc && local == InquiryTime.InSofia(DateTime.SpecifyKind(utc, DateTimeKind.Unspecified)),
                "UTC and SQL Server datetime2 values identify the same instant across Sofia transitions.");
        }
        return Task.CompletedTask;
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed record Response(int Status, string Location, string Language, string Raw, IList<SetCookieHeaderValue> Cookies)
    {
        public string Html => WebUtility.HtmlDecode(Raw);
    }

    private sealed class Fixture(WebApplication app, SqliteConnection connection, RequestDelegate handle) : IAsyncDisposable
    {
        public IServiceProvider Services => app.Services;
        public Dictionary<string, string> Cookies { get; } = new();

        public static async Task<Fixture> Create()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ApplicationName = typeof(AccountController).Assembly.FullName,
                EnvironmentName = Environments.Development
            });
            builder.Logging.ClearProviders();
            builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
            builder.Services.AddScoped<IPasswordHasher<AdminUser>, PasswordHasher<AdminUser>>();
            builder.Services.AddControllersWithViews().AddAdminLocalization();
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.Cookie.Name = ".AdminLocalizationTests.Auth";
                options.LoginPath = "/Admin/Account/Login";
                options.AccessDeniedPath = "/Admin/Account/AccessDenied";
            });
            builder.Services.AddAuthorization(options => options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin")));
            var app = builder.Build();
            var pipeline = new ApplicationBuilder(app.Services);
            pipeline.UseRouting();
            pipeline.UseAdminLocalization();
            pipeline.UseAuthentication();
            pipeline.UseAuthorization();
            pipeline.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute("areas", "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                endpoints.MapDefaultControllerRoute();
            });
            using var scope = app.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
            return new Fixture(app, connection, pipeline.Build());
        }

        public async Task SignIn()
        {
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var generatedPassword = Convert.ToHexString(RandomNumberGenerator.GetBytes(18)) + "a!";
            var admin = new AdminUser { Username = "fixture-admin", NormalizedUsername = "FIXTURE-ADMIN", IsActive = true };
            admin.PasswordHash = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AdminUser>>()
                .HashPassword(admin, generatedPassword);
            db.AdminUsers.Add(admin);
            await db.SaveChangesAsync();
            var login = await Get("/Admin/Account/Login");
            var signedIn = await Post("/Admin/Account/Login", new() { ["Username"] = admin.Username, ["Password"] = generatedPassword }, login);
            Check(signedIn.Status == 302 && Cookies.ContainsKey(".AdminLocalizationTests.Auth"), "Test user signs in through the existing login flow.");
        }

        public Task<Response> Get(string path, bool ajax = false) => Request(path, null, "", ajax);

        public Task<Response> Post(string path, Dictionary<string, StringValues> fields, Response? form = null, string pathBase = "")
        {
            if (form is not null)
            {
                var token = Regex.Match(form.Html, "name=\"__RequestVerificationToken\"[^>]+value=\"([^\"]+)\"");
                Check(token.Success, "Razor emits an antiforgery token.");
                fields["__RequestVerificationToken"] = token.Groups[1].Value;
            }
            return Request(path, fields, pathBase, false);
        }

        private async Task<Response> Request(string url, Dictionary<string, StringValues>? fields, string pathBase, bool ajax)
        {
            var uri = new Uri(new Uri("https://fixture.test"), url);
            using var scope = Services.CreateScope();
            var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
            context.Connection.RemoteIpAddress = IPAddress.Loopback;
            context.Request.Scheme = uri.Scheme;
            context.Request.Host = new HostString(uri.Authority);
            context.Request.PathBase = new PathString(pathBase);
            context.Request.Path = new PathString(uri.AbsolutePath);
            context.Request.QueryString = new QueryString(uri.Query);
            context.Request.Method = fields is null ? "GET" : "POST";
            context.Request.Headers.AcceptLanguage = "en-US";
            context.Request.Headers.Cookie = string.Join("; ", Cookies.Select(pair => $"{pair.Key}={pair.Value}"));
            if (ajax) context.Request.Headers.XRequestedWith = "XMLHttpRequest";
            if (fields is not null)
            {
                context.Request.ContentType = "application/x-www-form-urlencoded";
                context.Request.Form = new FormCollection(fields);
            }
            using var body = new MemoryStream();
            context.Response.Body = body;
            await handle(context);
            var cookies = context.Response.GetTypedHeaders().SetCookie;
            foreach (var cookie in cookies) Cookies[cookie.Name.ToString()] = cookie.Value.ToString();
            var location = context.Response.Headers.Location.ToString();
            if (location.StartsWith(uri.GetLeftPart(UriPartial.Authority), StringComparison.Ordinal))
                location = new Uri(location).PathAndQuery;
            return new Response(context.Response.StatusCode, location, context.Response.Headers.ContentLanguage.ToString(),
                Encoding.UTF8.GetString(body.ToArray()), cookies);
        }

        public async ValueTask DisposeAsync()
        {
            await app.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
