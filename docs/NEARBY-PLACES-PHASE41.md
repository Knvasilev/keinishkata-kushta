# Phase 4.1 — Nearby places

Prepared for owner review on 18 November 2026, from `feature/website-redesign` at `6bef51c`. The public route is `/Places`. Both languages use the existing card grid and contact CTA.

This note records the Phase 4.1 baseline. The owner approved the final redesign on 7 December 2026. The current layout, photo licences, directions and remaining checks are documented in the [Phase 4.2 guide](NEARBY-PLACES-PHASE42.md).

## Featured inventory and photographs

The table follows public display order. The exact BG/EN descriptions and nested labels are together in [PlacesController.cs](../KeinishkataKushta/Controllers/PlacesController.cs). No destination photograph with documented reuse permission was identified among the tracked project assets or supplied with the brief. This applies to all six subjects below. Runtime guest uploads were outside the review.

| Bulgarian / English card | Guest experience and information source | Photograph to request |
| --- | --- | --- |
| Геопарк „Искър–Панега“ / Iskar–Panega Geopark | The riverside section follows the Zlatna Panega into the gorge. [Lukovit guide in Bulgarian](https://geopark.lukovit.bg/11_2.html) · [English](https://geopark.lukovit.bg/e_11_2.html) | A view along the wooden walkway with the river and rock face in the same frame. |
| Пещера „Съева дупка“ / Saeva Dupka Cave | A guided walk through illuminated chambers, with a haystack-shaped stalagmite in the first hall. [Bulgarian Tourist Union](https://www.btsbg.org/node/541) · [English visitor guide](https://kilometri.bg/en/view/saeva-dupka-cave) | The Kupena stalagmite seen from the visitor path, with the cave operator’s photography permission. |
| Пещера „Проходна“ — Очите на Бога / Prohodna Cave — Eyes of God | The two openings in the roof frame the sky above the visitor. [Visit Bulgaria in Bulgarian](https://visitbulgaria.com/bg/пещера-проходна/) · [English](https://visitbulgaria.com/prohodna-cave/) | Both openings seen from the cave floor, with enough of the rock vault to show their scale. |
| Каменните къщи / Stone Houses | The handmade details are the focus. The text identifies two separate groups. The bilingual cards share a Bulgarian illustrated account with a section for each site. [First-hand location guide](https://preotkrii.bg/kamennite-kasthichki-kraj-lukovit/) | A façade showing the stonework at the selected property. Record which site it depicts before selecting a cover. |
| Ловеч — старият квартал Вароша / Lovech — Varosha Old Town | Cross the bridge and explore the cobbled streets and hillside fortress. [Lovech Tourism](https://tourism.lovech.bg/bg/turisticheski-obekti/air-varosha) · [English guide](https://visitbulgaria.com/architectural-and-historical-reservation-varosha-lovech/) | A Varosha lane with timber gates and Revival-era houses. A bridge view from the old-town bank is an alternative. |
| Крушунски водопади / Krushuna Waterfalls | The marked path in Maarata gives views of pale travertine terraces and turquoise pools. [Letnitsa Municipality in Bulgarian](https://letnitsa.bg/bg/node/3996) · [English](https://letnitsa.bg/en/node/3996) | A cascade and its stepped pools from a permitted viewpoint on the marked path. |

### Lovech itinerary

The Bulgarian **Какво да разгледате** and English **What to see** lists contain the same five stops in this order.

1. Покритият мост / Covered Bridge
2. Ловешката крепост „Хисаря“ / Hisarya Fortress
3. Паметникът на Васил Левски / Vasil Levski Monument
4. Старинните улици на Вароша / Varosha Old Town Streets
5. Зоопарк Ловеч / Lovech Zoo, explicitly described as a nearby stop in Stratesh Park. [Municipal zoo entry](https://tourism.lovech.bg/bg/turisticheski-obekti/zoopark-lovech/)

## Travel evidence

Driving origin for all six entries is **Кейнишката къща, ул. Захари Стоянов 30, с. Дъбен, община Луковит, България**. The contact page uses an address search. The directory listing for the house gives different points in its address and GPS fields. The route lookup from the street address to the geopark parking area returned no readable driving result. No reviewed source established a door-to-arrival driving distance or time for any of the six cards. [House listing](https://severbg.com/item/keynishkata-kashta-daben/) · [Municipal description of the geopark entrance on road I-3](https://www.lukovit.bg/bg/geopark-iskar-panega/mestonahozhdenie-na-geopark-iskar-panega/)

| Destination | Public map target and intended driving arrival | Drive km | Drive min | Published walking distance and scope |
| --- | --- | ---: | ---: | --- |
| Iskar–Panega | [Trailhead parking off I-3](https://mapcarta.com/W425624285) at the Lukovit end of the riverside section. | ~12.5¹ | ~15¹ | Pending. The riverside boardwalk and the longer route towards Karlukovo have different endpoints. |
| Saeva Dupka | [Cave near Brestnitsa](https://mapcarta.com/N1599630690). Confirm the car park or drop-off before measuring the drive. | Pending | Pending | **~0.45 km round trip** from the entrance through the cave and back, excluding the approach from parking. [Petar Stefanov, *Integrated Monitoring of the Saeva Dupka Cave System*, 2020](https://geoproblems.eu/wp-content/uploads/2021/02/2020_4/1_stefanov.pdf) |
| Prohodna | [Roadside parking by the cave entrance](https://mapcarta.com/N9129657705) near Karlukovo. | Pending | Pending | Pending. Published rock-bridge dimensions do not measure a visitor’s walk from parking and back. |
| Stone Houses | Withheld until the owner identifies one site and a visitor arrival point. | Pending | Pending | Pending selection. |
| Varosha | [Old quarter in Lovech](https://mapcarta.com/N5639435504). Choose a public parking or drop-off point for the bridge and old town. | Pending | Pending | A choice of stops. No single itinerary length established. |
| Krushuna | [Waterfall in Maarata](https://mapcarta.com/N5903307485). Confirm the visitor car park at the park entrance for routing. | Pending | Pending | Pending for the waterfall paths. The municipal **3 km** figure describes a separate walk from Krushuna towards Karpachevo. [Municipal route description](https://www.letnitsa.bg/en/node/3941) |

¹ Owner estimate for driving only. Both numbers are held here for verification and omitted from the public model. All six suggested visit durations are also unset. For each new driving value, record the map provider, date, exact origin and road-accessible endpoint here. For a new walking value, record the route name, boundaries, distance type and source before populating the card.

## Links and retained destinations

The original page used six Google Maps name searches. The queries named the Covered Bridge in Lovech, Varosha in Lovech, Devetashka Cave, Krushuna Waterfalls, Kakrina Inn and Troyan Monastery respectively. Interactive Google results could not be confirmed in the text browser. The five public map targets above are identifiable OpenStreetMap features on Mapcarta. The geopark and Prohodna links say **Show parking on map** in English and **Паркинг на картата** in Bulgarian. Saeva Dupka, Varosha and Krushuna link to the attraction itself. The Varosha feature was verified from its indexed name, municipality and feature ID. Direct retrieval of that page returned a cache error, so an interactive click remains on the QA list.

| Original card | Information-link audit and disposition |
| --- | --- |
| Covered Bridge | The former national tourism article redirected to the tourism homepage. The bridge is now a named stop in the Varosha guide. Its standalone map action was retired with the standalone card. |
| Varosha | The former information URL opened Lovech’s municipal homepage. The featured card links directly to BG/EN old-town articles. |
| Devetashka Cave | The original [cave article](https://kilometri.bg/en/view/devetashka-cave) identifies the cave near Devetaki. The complete bilingual entry and its original map search are retained for future use. |
| Krushuna Waterfalls | The [former waterfall article](https://www.waterfallsbg.info/en/krushunski-waterfalls) resolves to the correct destination. The featured card uses Letnitsa’s BG/EN waterfall trail pages. |
| Kakrina Inn | Replaced the general web search with the [Lovech Regional History Museum’s inn page](https://lovech-museum.bg/kukrinsko-hanche/). The bilingual entry and its map search are retained for future use. |
| Troyan Monastery | Replaced the general web search with the [monastery’s website](https://www.troyanmonastery.com/). The bilingual entry and its map search are retained for future use. |

## Implementation and files

The catalogue lives in MVC code. The controller marks the six featured entries explicitly and passes them to the view in editorial order. The former distance string contained locality names. Its replacement, `Locality`, keeps those names separate from numerical travel fields. A drive carries its arrival point and independently optional kilometres and minutes. A walk carries a name, kilometres and a one-way, round-trip or loop designation. A suggested visit duration can be shown when a walk has no measured length. Razor formats numbers for the active site language and omits absent details. Existing query/cookie language selection and Bulgarian fallback still apply.

| Files | Change |
| --- | --- |
| [PlacesController.cs](../KeinishkataKushta/Controllers/PlacesController.cs) · [NearbyPlaceViewModel.cs](../KeinishkataKushta/Models/NearbyPlaceViewModel.cs) | Bilingual catalogue, reserve entries, Lovech stops, optional map and travel fields. |
| [Index.cshtml](../KeinishkataKushta/Views/Places/Index.cshtml) · [SiteText.cs](../KeinishkataKushta/Infrastructure/SiteText.cs) | Conditional map action, travel labels and nested list within existing cards. External actions use HTTPS and `rel="noopener noreferrer"`. |
| [NearbyPlacesChecks.cs](../tests/GalleryUpload.Tests/NearbyPlacesChecks.cs) · [test registration](../tests/GalleryUpload.Tests/Program.cs) | In-memory MVC/Razor checks for both languages and for partially populated travel fields using synthetic values. |
| [README](../README.md) · [architecture](../ARCHITECTURE.md) · [development log](../DEVLOG.md) · this note | Guide entry point, current architecture, verification and owner decisions. |

## Owner review and manual QA

1. Choose **the houses near Karlukovo** or **the houses at Zlaten Park in Lukovit**. Supply the visitor entrance, current access arrangements and a photograph for that specific site. The public overview describes both options and offers one article covering both.
2. Confirm the guest-house departure pin and arrival points, especially the geopark trailhead for the provisional 12.5 km / 15 min. Capture the measured driving routes and confirm any walking section or visit time to be added.
3. Review both languages and provide owned or rights-cleared images with the site, photographer, permission and any required credit recorded. Photography and layout work await explicit Phase 4.2 approval.
4. On a review instance, open `/Places?lang=bg` and `/Places?lang=en`. Check all information and map buttons on desktop and a phone, including the two parking pins. Check keyboard focus, the language switch and contact CTA. At 320, 375, 768, 1024 and 1440 CSS pixels check the long titles and Lovech list, then test zoom/reflow and reduced motion. These browser and on-the-ground route checks remain pending.

The [development log](../DEVLOG.md) records executed builds and tests. The page checks exercise the compiled view without launching the real application or accessing a guest database.
