using KeinishkataKushta.Infrastructure;
using KeinishkataKushta.Models;
using Microsoft.AspNetCore.Mvc;

namespace KeinishkataKushta.Controllers
{
    public class PlacesController : Controller
    {
        public IActionResult Index()
        {
            var en = SiteText.Lang(HttpContext) == "en";
            const string shareAlike4 = "https://creativecommons.org/licenses/by-sa/4.0/";

            var places = new List<NearbyPlaceViewModel>
            {
                new()
                {
                    IsFeatured = true,
                    Name = en ? "Iskar–Panega Geopark" : "Геопарк „Искър–Панега“",
                    Photo = new("iskar-panega", en ? "Wooden walkway between a limestone cliff and the Zlatna Panega River"
                        : "Дървена пътека между варовиков отвес и река Златна Панега",
                        "Yani Yakov Photography", "Iskar_Panega.jpg", "CC BY-SA 4.0", shareAlike4),
                    Category = en ? "Riverside walk" : "Крайречна разходка",
                    Locality = en ? "Near Lukovit" : "Край Луковит",
                    Description = en
                        ? "Follow the Zlatna Panega River into a limestone gorge. A wooden walkway along the rock face lets you look straight down into the water."
                        : "Тръгнете покрай река Златна Панега към варовиковия каньон. От дървената пътека край скалния отвес можете да надникнете право във водата.",
                    VisitUrl = en ? "https://geopark.lukovit.bg/e_11_2.html" : "https://geopark.lukovit.bg/11_2.html",
                    Drive = new(en ? "the riverside trail car park" : "паркинга при крайречната екопътека",
                        12.5m, 25, "43.18715,24.15989")
                },
                new()
                {
                    IsFeatured = true,
                    Name = en ? "Saeva Dupka Cave" : "Пещера „Съева дупка“",
                    Photo = new("saeva-dupka", en ? "Rows of illuminated, fluted rock formations inside Saeva Dupka"
                        : "Осветени редици от набраздени скални образувания в Съева дупка",
                        "Vislupus", "Saeva_Dupka_018.jpg", "CC BY-SA 4.0", shareAlike4),
                    Category = en ? "Cave" : "Пещера",
                    Locality = en ? "Near Brestnitsa" : "Край Брестница",
                    Description = en
                        ? "Explore the illuminated chambers with a guide. Look for the haystack-shaped stalagmite that gives the first chamber its name."
                        : "Разгледайте осветените зали с екскурзовод. В първата потърсете сталагмита, който прилича на купа сено и е дал името на залата.",
                    Walk = new WalkingRoute(en ? "Guided route inside the cave" : "Обиколка с екскурзовод в пещерата",
                        0.45m, TrailDistanceType.RoundTrip),
                    VisitUrl = en ? "https://kilometri.bg/en/view/saeva-dupka-cave" : "https://www.btsbg.org/node/541",
                    Drive = new(en ? "the cave car park" : "паркинга на пещерата", 20m, 35, "43.04771,24.18350")
                },
                new()
                {
                    IsFeatured = true,
                    Name = en ? "Prohodna Cave — Eyes of God" : "Пещера „Проходна“ — Очите на Бога",
                    Photo = new("prohodna", en ? "Daylight through the two natural openings in Prohodna’s vault"
                        : "Дневна светлина през двата естествени отвора в свода на Проходна",
                        "Vassia Atanassova – Spiritia", "Prohodna-eyes1.JPG", en ? "Public domain" : "Обществено достояние",
                        "https://commons.wikimedia.org/wiki/File:Prohodna-eyes1.JPG#Licensing"),
                    Category = en ? "Cave" : "Пещера",
                    Locality = en ? "Near Karlukovo" : "Край Карлуково",
                    Description = en
                        ? "Step inside this natural rock tunnel and look up. Two eye-shaped openings frame the sky and let daylight reach the cave floor."
                        : "Влезте под скалния свод и погледнете нагоре. През два отвора с форма на очи се вижда небето, а дневната светлина стига чак до пода на пещерата.",
                    VisitUrl = en ? "https://visitbulgaria.com/prohodna-cave/" : "https://visitbulgaria.com/bg/пещера-проходна/",
                    Drive = new(en ? "the roadside cave car park" : "паркинга край пътя до пещерата",
                        19.5m, 40, "43.17534,24.07577")
                },
                new()
                {
                    IsFeatured = true,
                    Name = en ? "Stone Houses" : "Каменните къщи",
                    Photo = new("stone-houses", en ? "Low stone house near Karlukovo with round windows and stone chimneys"
                        : "Ниска каменна къща край Карлуково с кръгли прозорци и каменни комини",
                        "Termininja", "Stone_Houses_Karlukovo_1.jpg", "CC0 1.0", "https://creativecommons.org/publicdomain/zero/1.0/",
                        en ? "Pictured near Karlukovo" : "На снимката — край Карлуково"),
                    Category = en ? "Architecture" : "Архитектура",
                    Locality = en ? "Lukovit area" : "Луковитски край",
                    Description = en
                        ? "Look closely at the stonework of these little houses and their hand-shaped details. There are two separate groups to discover, one near Karlukovo and one in Lukovit’s Zlaten Park."
                        : "Вгледайте се в зидарията на малките къщи и в ръчно оформените детайли. Има две отделни групи къщи — едната край Карлуково, а другата в Златния парк в Луковит.",
                    VisitUrl = "https://preotkrii.bg/kamennite-kasthichki-kraj-lukovit/"
                },
                new()
                {
                    IsFeatured = true,
                    Name = en ? "Lovech — Varosha Old Town" : "Ловеч — старият квартал Вароша",
                    Photo = new("lovech", en ? "The Covered Bridge spans the Osam below the wooded slopes of Lovech"
                        : "Покритият мост над Осъм и зелените склонове на Ловеч",
                        "Gvm", "Lovech_covered_bridge.jpg", "CC BY-SA 3.0", "https://creativecommons.org/licenses/by-sa/3.0/"),
                    Category = en ? "Old town walk" : "Градска разходка",
                    Locality = en ? "Lovech" : "Ловеч",
                    Description = en
                        ? "Cross the Covered Bridge over the Osam and follow the cobbled lanes between timber gates and Revival-era houses. Continue uphill to the medieval fortress for a view over Lovech."
                        : "Минете по Покрития мост над Осъм и тръгнете по калдъръмените улички между дървени порти и възрожденски къщи. Изкачете се до средновековната крепост за гледка към Ловеч.",
                    PointsOfInterest = [
                        en ? "Covered Bridge" : "Покритият мост",
                        en ? "Hisarya Fortress" : "Ловешката крепост „Хисаря“",
                        en ? "Vasil Levski Monument" : "Паметникът на Васил Левски",
                        en ? "Varosha Old Town Streets" : "Старинните улици на Вароша",
                        en ? "Lovech Zoo — a nearby stop in Stratesh Park" : "Зоопарк Ловеч — допълнителна спирка в парк „Стратеш“"
                    ],
                    VisitUrl = en ? "https://visitbulgaria.com/architectural-and-historical-reservation-varosha-lovech/"
                        : "https://tourism.lovech.bg/bg/turisticheski-obekti/air-varosha",
                    Drive = new(null, 58m, 55, "43.1304,24.7150")
                },
                new()
                {
                    IsFeatured = true,
                    Name = en ? "Krushuna Waterfalls" : "Крушунски водопади",
                    Photo = new("krushuna", en ? "Water cascading over several wooded terraces at Krushuna"
                        : "Водата се спуска по няколко тераси сред зеленината при Крушуна",
                        "Elena Tatiana Chis", "Krushuna_Falls_1.jpg", "CC BY-SA 4.0", shareAlike4),
                    Category = en ? "Waterfalls" : "Водопади",
                    Locality = en ? "Near Krushuna" : "Край Крушуна",
                    Description = en
                        ? "Water spills over pale travertine terraces into turquoise pools at Maarata. Follow the marked path for a closer look at the cascades."
                        : "В местността Маарата водата се спуска по светли бигорови тераси и се събира в тюркоазени вирове. По маркираната пътека можете да разгледате каскадите отблизо.",
                    VisitUrl = en ? "https://letnitsa.bg/en/node/3996" : "https://letnitsa.bg/bg/node/3996",
                    Drive = new(null, 92m, 95, "43.250134,25.035936")
                },
                // Retained for a future edition of the local guide.
                new()
                {
                    Name = en ? "Devetashka Cave" : "Деветашка пещера",
                    Category = en ? "Nature" : "Природа",
                    Locality = en ? "Near Devetaki" : "край Деветаки",
                    Description = en
                        ? "One of Bulgaria's most impressive caves, known for its huge open halls, natural light, and bat colonies."
                        : "Една от най-впечатляващите пещери в България, известна с огромните си зали, естествената светлина и колониите прилепи.",
                    VisitUrl = "https://kilometri.bg/en/view/devetashka-cave",
                    MapUrl = "https://www.google.com/maps/search/?api=1&query=Devetashka+Cave"
                },
                new()
                {
                    Name = en ? "Kakrina Inn" : "Къкринското ханче",
                    Category = en ? "History" : "История",
                    Locality = en ? "Near Kakrina" : "край Къкрина",
                    Description = en
                        ? "A historic place connected with Vasil Levski, suitable for a short cultural stop while exploring the region."
                        : "Историческо място, свързано с Васил Левски, подходящо за кратка културна спирка в района.",
                    VisitUrl = "https://lovech-museum.bg/kukrinsko-hanche/",
                    MapUrl = "https://www.google.com/maps/search/?api=1&query=Kakrina+Inn"
                },
                new()
                {
                    Name = en ? "Troyan Monastery" : "Троянски манастир",
                    Category = en ? "Day trip" : "Еднодневна разходка",
                    Locality = en ? "Troyan region" : "Троянски район",
                    Description = en
                        ? "A larger day-trip option with mountain scenery, monastery architecture, and traditional craft villages nearby."
                        : "По-дълга разходка с планински пейзажи, манастирска архитектура и близки села с традиционни занаяти.",
                    VisitUrl = "https://www.troyanmonastery.com/",
                    MapUrl = "https://www.google.com/maps/search/?api=1&query=Troyan+Monastery"
                }
            };

            return View(places.Where(place => place.IsFeatured).ToList());
        }
    }
}
