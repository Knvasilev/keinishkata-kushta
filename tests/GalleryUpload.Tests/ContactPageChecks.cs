using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using KeinishkataKushta.Controllers;
using KeinishkataKushta.Data;
using KeinishkataKushta.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;

internal static class ContactPageChecks
{
    public static async Task Submission()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(HomeController).Assembly.FullName
        });
        builder.Logging.ClearProviders();
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));
        builder.Services.AddControllersWithViews();
        await using var app = builder.Build();
        var pipeline = new ApplicationBuilder(app.Services);
        pipeline.UseRouting();
        pipeline.UseEndpoints(endpoints => endpoints.MapDefaultControllerRoute());
        var handle = pipeline.Build();
        using var dbScope = app.Services.CreateScope();
        var db = dbScope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        foreach (var language in new[] { "bg", "en" })
        {
            var english = language == "en";
            var cookies = new Dictionary<string, string>();
            var page = await Request();
            Require(page.Status == 200 && page.Html.Contains($"action=\"/Home/Contact?lang={language}\""), "GET and localized form destination");
            Require(page.Html.Contains($"<h1>{(english ? "Get in touch" : "Свържете се с нас")}</h1>"), "Localized heading");
            var maps = QueryHelpers.ParseQuery(new Uri(SiteContact.DirectionsToHouse(app.Configuration)).Query);
            Require(page.Html.Contains(SiteContact.DirectionsToHouse(app.Configuration))
                && maps["api"] == "1" && !maps.ContainsKey("origin") && !maps.ContainsKey("origin_place_id"), "Arrival link without fixed origin");

            var form = new Dictionary<string, StringValues>
            {
                ["Name"] = "Example visitor",
                ["Email"] = "invalid-email",
                ["Message"] = "Sample enquiry"
            };
            Require((await Request(form)).Status == 400, "A POST without an antiforgery token is rejected");
            var token = Regex.Match(page.Html, "name=\"__RequestVerificationToken\"[^>]+value=\"([^\"]+)\"");
            Require(token.Success, "Razor emits an antiforgery token");
            form["__RequestVerificationToken"] = token.Groups[1].Value;

            var countBefore = await db.ContactMessages.CountAsync();
            var invalid = await Request(form);
            var emailError = english ? "Enter a valid email address." : "Въведете валиден имейл адрес.";
            Require(invalid.Status == 200 && invalid.Html.Contains($">{emailError}</span>")
                && invalid.Html.Contains($"data-val-email=\"{emailError}\""), "Localized email error on the server and client");
            Require(invalid.Html.Contains("value=\"Example visitor\"") && invalid.Html.Contains("value=\"invalid-email\"")
                && invalid.Html.Contains("Sample enquiry</textarea>") && invalid.Html.Contains("aria-invalid=\"true\""), "Invalid submissions retain drafts and mark the field");
            Require(await db.ContactMessages.CountAsync() == countBefore, "Invalid submissions are not saved");

            form["Email"] = $"contact-{language}@example.test";
            var posted = await Request(form);
            Require(posted.Status == 302 && posted.Location == $"/Home/Contact?lang={language}", "Valid submissions redirect in the same language");
            var saved = await db.ContactMessages.SingleAsync(message => message.Email == $"contact-{language}@example.test");
            Require(saved.Name == "Example visitor" && saved.Phone == null && saved.Message == "Sample enquiry", "Valid submissions save with optional phone omitted");
            var confirmation = await Request();
            var success = english ? "Thank you. We've received your inquiry." : "Благодарим ви. Получихме запитването ви.";
            Require(confirmation.Html.Contains("role=\"status\"") && confirmation.Html.Contains(success), "Localized receipt status");
            Require(!(await Request()).Html.Contains(success)
                && await db.ContactMessages.CountAsync() == countBefore + 1, "Refreshing the receipt does not submit again");

            async Task<(int Status, string Html, string Location)> Request(Dictionary<string, StringValues>? fields = null)
            {
                using var scope = app.Services.CreateScope();
                var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
                context.Request.Path = "/Home/Contact";
                context.Request.QueryString = new QueryString($"?lang={language}");
                context.Request.Method = fields == null ? "GET" : "POST";
                context.Request.Headers.Cookie = string.Join("; ", cookies.Select(pair => $"{pair.Key}={pair.Value}"));
                if (fields != null)
                {
                    context.Request.ContentType = "application/x-www-form-urlencoded";
                    context.Request.Form = new FormCollection(fields);
                }
                using var body = new MemoryStream();
                context.Response.Body = body;
                await handle(context);
                foreach (var cookie in context.Response.GetTypedHeaders().SetCookie)
                    cookies[cookie.Name.ToString()] = cookie.Value.ToString();

                return (context.Response.StatusCode, WebUtility.HtmlDecode(Encoding.UTF8.GetString(body.ToArray())),
                    context.Response.Headers.Location.ToString());
            }
        }
    }

    public static Task Directions()
    {
        var defaults = new ConfigurationBuilder().Build();
        var url = new Uri(SiteContact.DirectionsToHouse(defaults));
        var query = QueryHelpers.ParseQuery(url.Query);
        Require(url.GetLeftPart(UriPartial.Path) == "https://www.google.com/maps/dir/"
            && query.Count == 2 && query["api"] == "1" && query["destination"] == SiteContact.DirectionsOrigin,
            "The default is the verified property address");

        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Places:DirectionsOrigin"] = " Test address & driveway ",
            ["Places:DirectionsOriginPlaceId"] = " fixture-id "
        }).Build();
        query = QueryHelpers.ParseQuery(new Uri(SiteContact.DirectionsToHouse(config)).Query);
        Require(query.Count == 3 && query["destination"] == "Test address & driveway"
            && query["destination_place_id"] == "fixture-id", "The configured address and Place ID are used solely as destination");
        return Task.CompletedTask;
    }

    private static void Require(bool condition, string detail)
    {
        if (!condition) throw new InvalidOperationException(detail);
    }
}
