# Nearby places — photography and directions

Phase 4.2, 18 November 2026. The six Phase 4.1 entries now use local photographs above white information panels. The grid switches from one column to two at 768 CSS pixels. Each card keeps its original bilingual description. Lovech’s five-stop list still identifies the zoo as a separate stop in Stratesh Park. [Phase 4.1 content and sources](NEARBY-PLACES-PHASE41.md)

## Driving from the guest house

The default Google Maps origin is **Кейнишката къща, ул. Захари Стоянов 30, с. Дъбен, община Луковит, България**. The owner confirmed that the street address should be used until a driveway pin is available. The two optional ASP.NET configuration keys are `Places:DirectionsOrigin` (address or latitude,longitude) and `Places:DirectionsOriginPlaceId`. Setting a Place ID keeps the required origin text alongside it. Refresh the planning estimates if the departure point changes.

The Google Maps links open in a new tab with `noopener noreferrer`. Each carries `api=1`, the encoded origin, a verified arrival coordinate and `travelmode=driving`. Google Maps chooses the route when the guest opens the link. The web application makes no routing requests. [Google Maps URL specification](https://developers.google.com/maps/documentation/urls/get-started)

| Destination | Default directions and evidence for arrival | Original OSRM road distance / model time | Approximation on card |
| --- | --- | ---: | --- |
| Iskar–Panega | [Directions to trailhead parking](https://www.google.com/maps/dir/?api=1&origin=%D0%9A%D0%B5%D0%B9%D0%BD%D0%B8%D1%88%D0%BA%D0%B0%D1%82%D0%B0%20%D0%BA%D1%8A%D1%89%D0%B0%2C%20%D1%83%D0%BB.%20%D0%97%D0%B0%D1%85%D0%B0%D1%80%D0%B8%20%D0%A1%D1%82%D0%BE%D1%8F%D0%BD%D0%BE%D0%B2%2030%2C%20%D1%81.%20%D0%94%D1%8A%D0%B1%D0%B5%D0%BD%2C%20%D0%BE%D0%B1%D1%89%D0%B8%D0%BD%D0%B0%20%D0%9B%D1%83%D0%BA%D0%BE%D0%B2%D0%B8%D1%82%2C%20%D0%91%D1%8A%D0%BB%D0%B3%D0%B0%D1%80%D0%B8%D1%8F&destination=43.18715%2C24.15989&travelmode=driving) · [Lukovit parking area](https://mapcarta.com/W425624285) | 12.538 km / 25.9 min | **12.5 km / 25 min** |
| Saeva Dupka | [Directions to cave parking](https://www.google.com/maps/dir/?api=1&origin=%D0%9A%D0%B5%D0%B9%D0%BD%D0%B8%D1%88%D0%BA%D0%B0%D1%82%D0%B0%20%D0%BA%D1%8A%D1%89%D0%B0%2C%20%D1%83%D0%BB.%20%D0%97%D0%B0%D1%85%D0%B0%D1%80%D0%B8%20%D0%A1%D1%82%D0%BE%D1%8F%D0%BD%D0%BE%D0%B2%2030%2C%20%D1%81.%20%D0%94%D1%8A%D0%B1%D0%B5%D0%BD%2C%20%D0%BE%D0%B1%D1%89%D0%B8%D0%BD%D0%B0%20%D0%9B%D1%83%D0%BA%D0%BE%D0%B2%D0%B8%D1%82%2C%20%D0%91%D1%8A%D0%BB%D0%B3%D0%B0%D1%80%D0%B8%D1%8F&destination=43.04771%2C24.18350&travelmode=driving) · [Local operator’s parking coordinates near Brestnitsa](https://lednicata.com/coordinates) | 19.882 km / 36.5 min | **20 km / 35 min** |
| Prohodna | [Directions to roadside visitor parking](https://www.google.com/maps/dir/?api=1&origin=%D0%9A%D0%B5%D0%B9%D0%BD%D0%B8%D1%88%D0%BA%D0%B0%D1%82%D0%B0%20%D0%BA%D1%8A%D1%89%D0%B0%2C%20%D1%83%D0%BB.%20%D0%97%D0%B0%D1%85%D0%B0%D1%80%D0%B8%20%D0%A1%D1%82%D0%BE%D1%8F%D0%BD%D0%BE%D0%B2%2030%2C%20%D1%81.%20%D0%94%D1%8A%D0%B1%D0%B5%D0%BD%2C%20%D0%BE%D0%B1%D1%89%D0%B8%D0%BD%D0%B0%20%D0%9B%D1%83%D0%BA%D0%BE%D0%B2%D0%B8%D1%82%2C%20%D0%91%D1%8A%D0%BB%D0%B3%D0%B0%D1%80%D0%B8%D1%8F&destination=43.17534%2C24.07577&travelmode=driving) · [Mapped parking by the cave entrance](https://mapcarta.com/N9129657705) | 19.353 km / 41.0 min | **19.5 km / 40 min** |
| Stone Houses | Owner will identify either Karlukovo or Zlaten Park/Lukovit. The card has an information link covering both sites. | Pending | Omitted |
| Varosha, Lovech | [Directions to riverside parking by Deli Hamam](https://www.google.com/maps/dir/?api=1&origin=%D0%9A%D0%B5%D0%B9%D0%BD%D0%B8%D1%88%D0%BA%D0%B0%D1%82%D0%B0%20%D0%BA%D1%8A%D1%89%D0%B0%2C%20%D1%83%D0%BB.%20%D0%97%D0%B0%D1%85%D0%B0%D1%80%D0%B8%20%D0%A1%D1%82%D0%BE%D1%8F%D0%BD%D0%BE%D0%B2%2030%2C%20%D1%81.%20%D0%94%D1%8A%D0%B1%D0%B5%D0%BD%2C%20%D0%BE%D0%B1%D1%89%D0%B8%D0%BD%D0%B0%20%D0%9B%D1%83%D0%BA%D0%BE%D0%B2%D0%B8%D1%82%2C%20%D0%91%D1%8A%D0%BB%D0%B3%D0%B0%D1%80%D0%B8%D1%8F&destination=43.1304%2C24.7150&travelmode=driving) · [Parking location and visitor reports](https://park4night.com/en/place/241474) | 66.700 km / 77.0 min | **58 km / ≈ 55 min** (owner estimate) |
| Krushuna Waterfalls | [Directions to Maarata visitor parking](https://www.google.com/maps/dir/?api=1&origin=%D0%9A%D0%B5%D0%B9%D0%BD%D0%B8%D1%88%D0%BA%D0%B0%D1%82%D0%B0%20%D0%BA%D1%8A%D1%89%D0%B0%2C%20%D1%83%D0%BB.%20%D0%97%D0%B0%D1%85%D0%B0%D1%80%D0%B8%20%D0%A1%D1%82%D0%BE%D1%8F%D0%BD%D0%BE%D0%B2%2030%2C%20%D1%81.%20%D0%94%D1%8A%D0%B1%D0%B5%D0%BD%2C%20%D0%BE%D0%B1%D1%89%D0%B8%D0%BD%D0%B0%20%D0%9B%D1%83%D0%BA%D0%BE%D0%B2%D0%B8%D1%82%2C%20%D0%91%D1%8A%D0%BB%D0%B3%D0%B0%D1%80%D0%B8%D1%8F&destination=43.250134%2C25.035936&travelmode=driving) · [Entrance parking](https://grupabiwakowa.pl/wodospady-krushuna-kruszuna) · [Independent mapped car park](https://www.campercontact.com/en/bulgaria/lovech/krushuna/218866/parking-%D0%BA%D1%80%D1%83%D1%88%D1%83%D0%BD%D0%B0) | 120.919 km / 124.7 min | **92 km / ≈ 95 min** (owner estimate) |

### How the figures were checked

A one-time OSRM car-profile table returned road metres and modelled seconds for the five arrival points. The two local coordinates in the guest-house directory listing were checked separately. Both snapped to the same road point (43.121176, 24.226988), approximately 91 m and 38 m from the published points, and returned identical values for every trip. The address in the directions URL is owner-confirmed. The exact driveway, traffic, speed on the day and parking-space availability are unverified. Google may recommend a different route. [House listing](https://severbg.com/item/keynishkata-kashta-daben/) · [Reproduce the route matrix](https://routing.openstreetmap.de/routed-car/table/v1/driving/24.227005,43.121998;24.226974,43.121521;24.15989,43.18715;24.18350,43.04771;24.07577,43.17534;24.7150,43.1304;25.035936,43.250134?sources=0;1&destinations=2;3;4;5;6&annotations=distance,duration) · [OSRM table semantics](https://project-osrm.org/docs/v5.24.0/api/#table-service) · [Map data © OpenStreetMap contributors](https://www.openstreetmap.org/copyright)

The original OSRM planning times were rounded to five minutes. The Varosha and Krushuna cards use approximate driving estimates supplied by the owner of Кейнишката къща. Google Maps continues to provide directions to the same visitor parking points. The geopark measurement supports the owner's provisional 12.5 km. For time, the card uses the measured route’s rounded 25 minutes. The only published walking figure is **about 0.45 km round trip inside Saeva Dupka with a guide**, excluding the approach from parking. Other walk lengths and visit durations are unset. [Saeva Dupka route study](https://geoproblems.eu/wp-content/uploads/2021/02/2020_4/1_stefanov.pdf)

### Travel information on the cards

The compact row shows road distance, approximate driving time and an optional arrival label. The Varosha and Krushuna rows show only the distance and time. Their directions still lead to the parking points listed above. The geopark figures read **12,5 км · ≈ 25 мин.** in Bulgarian and **12.5 km · ≈ 25 min** in English. Its published 25-minute estimate and the owner’s proposed 15 minutes still need comparison on the house-to-trailhead drive. Keep 25 minutes pending that check.

Saeva Dupka has a separate **Пешеходен маршрут / Walking trail** line with the cave tour name and round-trip distance. A card with just one driving figure displays that figure by itself. Stone Houses has no travel row while the destination is undecided. One localized disclaimer beneath the grid explains that estimates vary with the route and road conditions.

## Photograph register

All six are authentic Wikimedia Commons photographs. Card-sized JPEG sources were reviewed visually, cropped at 16:10 and encoded locally as WebP at **480 × 300** and **960 × 600**. The two variants per row are in [the places image directory](../KeinishkataKushta/wwwroot/images/places/). The adaptations of the share-alike photographs are distributed under the corresponding source licence. The public photo-credits disclosure includes the source title and link, author, licence and modification notice.

| WebP filename prefix | Subject and association | Source photograph / photographer | Terms for these derivatives |
| --- | --- | --- | --- |
| `iskar-panega` | Wooden walkway above the Zlatna Panega | [Iskar Panega.jpg](https://commons.wikimedia.org/wiki/File:Iskar_Panega.jpg) — Yani Yakov Photography | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |
| `saeva-dupka` | Illuminated formations inside Saeva Dupka | [Saeva Dupka 018.jpg](https://commons.wikimedia.org/wiki/File:Saeva_Dupka_018.jpg) — Vislupus | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |
| `prohodna` | Two skylights seen from inside Prohodna | [Prohodna-eyes1.JPG](https://commons.wikimedia.org/wiki/File:Prohodna-eyes1.JPG) — Vassia Atanassova – Spiritia | [Released into the public domain by the author](https://commons.wikimedia.org/wiki/File:Prohodna-eyes1.JPG#Licensing) |
| `stone-houses` | Stone house near **Karlukovo**, identified in the visible BG/EN caption. The pictured site does not select the future driving destination. | [Stone Houses Karlukovo 1.jpg](https://commons.wikimedia.org/wiki/File:Stone_Houses_Karlukovo_1.jpg) — Termininja | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) |
| `lovech` | Covered Bridge over the Osam, a stop on the Varosha itinerary | [Lovech covered bridge.jpg](https://commons.wikimedia.org/wiki/File:Lovech_covered_bridge.jpg) — Gvm | [CC BY-SA 3.0](https://creativecommons.org/licenses/by-sa/3.0/), selected from the offered licences |
| `krushuna` | Wooded waterfall terraces at Krushuna | [Krushuna Falls 1.jpg](https://commons.wikimedia.org/wiki/File:Krushuna_Falls_1.jpg) — Elena Tatiana Chis | [CC BY-SA 4.0](https://creativecommons.org/licenses/by-sa/4.0/) |

The first card loads eagerly and subsequent images load lazily. Intrinsic dimensions reserve space at both sizes. Missing records render localized fallback text server-side. A failed image request reveals the same text and removes the broken image and its location caption.

## Owner acceptance

On 7 December 2026 the owner reported completing the visual review and approved the final `/Places` page, including the simplified travel rows. That approval covers the photography-led responsive layout, six BG/EN attractions, Lovech sightseeing group, directions and photo credits. The approved rows show **58 km · ≈ 55 min** for Lovech and **92 km · ≈ 95 min** for Krushuna, with localized units and no parking descriptions.

## Verification

For a database-free preview from the solution directory, use the existing fixture and open `http://127.0.0.1:5192/Places?lang=bg` or `?lang=en`.

```powershell
dotnet run --project .\tests\Availability.Tests\Availability.Tests.csproj --no-build --no-restore -- --preview --contentRoot "$PWD\KeinishkataKushta"
```

On 7 December 2026, the solution and both .NET harnesses rebuilt with zero warnings and errors, and all 83 automated regression checks passed. The Razor checks verified the approved travel rows and five directions destinations in both languages.

In the separate database-free preview, headless Chrome rendered the final Razor page, local CSS and six photographs in both languages at 320, 375, 390, 768, 1024 and 1440 CSS pixels. It verified the column count, image decoding, text containment, keyboard navigation, credits, reduced motion, photo fallback and the offline calendar response. Keyboard activation opened tabs for all five Google Maps destinations. The test intercepted those requests and checked their URL parameters. The 390px Bulgarian and 1440px English screenshots used system fallback fonts. [Development log](../DEVLOG.md)

## Outstanding checks and decisions

- Confirm the preferred Stone Houses destination before adding directions or a drive estimate. If the owner selects Zlaten Park, revisit the Karlukovo photo and caption.
- Confirm the precise guest-house driveway and measure the Iskar–Panega drive if the owner wants to resolve the 25-minute displayed estimate and the proposed 15 minutes.
- Live Google Maps routes and app handoff on a phone, road approaches, physical-device touch, browser zoom and downloaded web fonts remain unverified in the automated runs.
