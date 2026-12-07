using System.Text;
using System.Xml.Linq;
using KeinishkataKushta.Controllers;
using KeinishkataKushta.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.WebUtilities;

internal static class NearbyPlacesChecks
{
    public static async Task FeaturedPages()
    {
        var bg = await RenderCards("bg");
        var en = await RenderCards("en");
        Require(bg.Select(Name).SequenceEqual(new[] { "Геопарк „Искър–Панега“", "Пещера „Съева дупка“",
            "Пещера „Проходна“ — Очите на Бога", "Каменните къщи", "Ловеч — старият квартал Вароша", "Крушунски водопади" }), "BG order");
        Require(en.Select(Name).SequenceEqual(new[] { "Iskar–Panega Geopark", "Saeva Dupka Cave",
            "Prohodna Cave — Eyes of God", "Stone Houses", "Lovech — Varosha Old Town", "Krushuna Waterfalls" }), "EN order");
        for (int i = 0; i < bg.Length; i++)
        {
            var bgText = Panel(bg[i]).Element("p")!.Value;
            var enText = Panel(en[i]).Element("p")!.Value;
            Require(bgText.Any(c => c >= 'А' && c <= 'я') && enText.Any(char.IsAsciiLetter) && bgText != enText, "Bilingual description");
            var photo = en[i].Descendants("img").Single();
            Require((string?)photo.Attribute("alt") != (string?)bg[i].Descendants("img").Single().Attribute("alt")
                && !string.IsNullOrWhiteSpace((string?)photo.Attribute("alt")) && ((string)photo.Attribute("srcset")!).Contains("480w,")
                && (string?)photo.Attribute("loading") == (i == 0 ? "eager" : "lazy"), "Responsive, localized photo");
        }
        foreach (var cards in new[] { bg, en })
        {
            var english = cards == en;
            for (int i = 0; i < cards.Length; i++)
            {
                var links = cards[i].Descendants("a").ToArray();
                Require(links.Length == (i == 3 ? 1 : 2), "Only confirmed map links render");
                string?[] arrivals = ["43.18715,24.15989", "43.04771,24.18350", "43.17534,24.07577", null, "43.1304,24.7150", "43.250134,25.035936"];
                if (arrivals[i] != null)
                {
                    var directions = new Uri((string)links[0].Attribute("href")!);
                    var query = QueryHelpers.ParseQuery(directions.Query);
                    Require(directions.GetLeftPart(UriPartial.Path) == "https://www.google.com/maps/dir/" && query.Count == 4
                        && query["api"] == "1" && query["travelmode"] == "driving" && query["destination"] == arrivals[i]
                        && query["origin"] == KeinishkataKushta.Infrastructure.SiteContact.DirectionsOrigin, "Directions endpoints and encoding");
                    Require(links[0].Value.StartsWith(english ? "Directions from the house" : "Маршрут от къщата"), "Localized directions action");
                }
                Require(links.All(link => (string?)link.Attribute("target") == "_blank"
                    && (string?)link.Attribute("rel") == "noopener noreferrer"
                    && new Uri((string)link.Attribute("href")!).Scheme == "https"), "External link attributes");
                Require(Panel(cards[i]).Elements("p").Count() == (i == 1 ? 3 : i == 3 ? 1 : 2), "Only verified travel details render");
            }
            var stops = cards.Single(card => Panel(card).Element("ul") != null);
            var drive = Panel(cards[0]).Elements("p").Single(p => (string?)p.Attribute("class") == "place-drive");
            Require(drive.Value.Contains(english ? "12.5 km" : "12,5 км")
                && drive.Value.Contains(english ? "≈ 25 min" : "≈ 25 мин.")
                && drive.Value.Contains(english ? "the riverside trail car park" : "паркинга при крайречната екопътека"), "Geopark drive to trailhead");
            foreach (var estimate in new[] { (Card: cards[4], Kilometres: 58, Minutes: 55), (Card: cards[5], Kilometres: 92, Minutes: 95) })
            {
                var values = Panel(estimate.Card).Descendants("span")
                    .Where(span => (string?)span.Attribute("class") == "place-drive-value")
                    .Select(span => span.Value.Trim());
                var expected = english
                    ? new[] { $"{estimate.Kilometres} km", $"≈ {estimate.Minutes} min" }
                    : new[] { $"{estimate.Kilometres} км", $"≈ {estimate.Minutes} мин." };
                Require(values.SequenceEqual(expected), $"Localized owner driving estimate for {Name(estimate.Card)}");
                Require(!Panel(estimate.Card).Descendants("span").Any(span => (string?)span.Attribute("class") == "place-arrival"),
                    $"No arrival description for {Name(estimate.Card)}");
            }
            Require(stops == cards[4] && Panel(stops).Element("h3")!.Value == (english ? "What to see" : "Какво да разгледате"), "Lovech grouping");
            Require(stops.Descendants("li").Select(li => li.Value).SequenceEqual(english
                ? new[] { "Covered Bridge", "Hisarya Fortress", "Vasil Levski Monument", "Varosha Old Town Streets", "Lovech Zoo — a nearby stop in Stratesh Park" }
                : new[] { "Покритият мост", "Ловешката крепост „Хисаря“", "Паметникът на Васил Левски", "Старинните улици на Вароша", "Зоопарк Ловеч — допълнителна спирка в парк „Стратеш“" }), "Lovech stops");
            var walk = Panel(cards[1]).Elements("p").Single(p => (string?)p.Attribute("class") == "place-walk");
            Require(walk.Element("strong")!.Value == (english ? "Walking trail" : "Пешеходен маршрут")
                && walk.Value.Contains(english ? "0.45 km (round trip)" : "0,45 км (отиване и връщане)"), "Separate qualified cave route");
        }
    }

    public static async Task OptionalTravel()
    {
        var samples = new List<NearbyPlaceViewModel>
        {
            new() { Drive = new("car park", 4.5m, null) },
            new() { Drive = new("entrance", null, 8), SuggestedVisitMinutes = 25 },
            new() { Drive = new("unknown", null, null), Walk = new("Marked path", 1.2m, TrailDistanceType.OneWay) },
            new() { Walk = new("Village circuit", 2m, TrailDistanceType.Loop), SuggestedVisitMinutes = 15 }
        };
        var cards = await RenderCards("en", samples);
        Require(cards[0].Value.Contains("car park") && cards[0].Value.Contains("4.5 km") && !cards[0].Value.Contains(" min"), "Distance only");
        Require(cards[1].Value.Contains("entrance") && cards[1].Value.Contains("≈ 8 min") && cards[1].Value.Contains("≈ 25 min") && !cards[1].Value.Contains(" km"), "Separate drive and visit times");
        Require(!cards.SelectMany(card => card.Descendants("span")).Any(span => (string?)span.Attribute("class") == "place-drive-separator"), "No orphan separator for partial or missing driving data");
        Require(cards[2].Value.Contains("Marked path") && cards[2].Value.Contains("≈ 1.2 km (one way)") && !cards[2].Value.Contains("unknown"), "Named one-way route");
        Require(cards[3].Value.Contains("Village circuit") && cards[3].Value.Contains("≈ 2 km (loop)") && !cards[3].Value.Contains("15 min"), "Loop and visit fallback");
        foreach (var lang in new[] { "bg", "en" })
        {
            var empty = (await RenderCards(lang, [new()])).Single();
            Require(!empty.Descendants("img").Any() && empty.Value.Contains(lang == "en" ? "Photo unavailable" : "Няма налична снимка"), "Missing photo fallback");
        }
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Places:DirectionsOrigin"] = "Test address & driveway", ["Places:DirectionsOriginPlaceId"] = "fixture-id"
        }).Build();
        var url = KeinishkataKushta.Infrastructure.SiteContact.DrivingDirections(config, "43.18715,24.15989");
        var query = QueryHelpers.ParseQuery(new Uri(url).Query);
        Require(query["origin"] == "Test address & driveway" && query["origin_place_id"] == "fixture-id", "Configurable origin and optional Place ID");
    }

    private static XElement Panel(XElement card) => card.Elements("div").Single(div => (string?)div.Attribute("class") == "place-panel");
    private static string Name(XElement card) => Panel(card).Element("h2")!.Value;

    // Run MVC and the compiled Razor view in memory, without Kestrel or website startup.
    private static async Task<XElement[]> RenderCards(string lang, List<NearbyPlaceViewModel>? samples = null)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { ApplicationName = typeof(PlacesController).Assembly.FullName });
        builder.Logging.ClearProviders();
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Services.AddControllersWithViews(options =>
        {
            if (samples != null) options.Filters.Add(new SampleFilter(samples));
        });
        await using var app = builder.Build();
        var pipeline = new ApplicationBuilder(app.Services);
        pipeline.UseRouting();
        pipeline.UseEndpoints(endpoints => endpoints.MapDefaultControllerRoute());
        using var scope = app.Services.CreateScope();
        var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        context.Request.Method = "GET";
        context.Request.Path = "/Places";
        context.Request.QueryString = new QueryString("?lang=" + lang);
        using var body = new MemoryStream();
        context.Response.Body = body;
        await pipeline.Build()(context);
        var html = Encoding.UTF8.GetString(body.ToArray());
        var main = html[html.IndexOf("<main ", StringComparison.Ordinal)..html.IndexOf("</main>", StringComparison.Ordinal)];
        Require(context.Response.StatusCode == 200 && main.Contains("href=\"/Home/Contact\""), "Rendered page and contact CTA");
        var start = html.IndexOf("<article", StringComparison.Ordinal);
        var end = html.LastIndexOf("</article>", StringComparison.Ordinal) + "</article>".Length;
        return XElement.Parse("<cards>" + html[start..end] + "</cards>").Elements("article").ToArray();
    }

    private sealed class SampleFilter(List<NearbyPlaceViewModel> samples) : ResultFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext context) =>
            ((ViewResult)context.Result).ViewData!.Model = samples;
    }

    private static void Require(bool condition, string detail)
    {
        if (!condition) throw new InvalidOperationException(detail);
    }
}
