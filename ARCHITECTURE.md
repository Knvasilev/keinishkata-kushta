# Existing architecture

Audit date: 2026-11-12. Source baseline: `feature/website-redesign` at `b95618a`. This describes repository code, not a verified deployed environment or live database. No runtime configuration values or private data were inspected for this audit.

## Solution and dependencies

`KeinishkataKushta.sln` contains two .NET 10 LTS projects with nullable reference types and implicit usings enabled:

| Component | Responsibility and dependencies |
| --- | --- |
| `KeinishkataKushta/KeinishkataKushta.Web.csproj` | ASP.NET Core MVC/Razor web host; references the Data project; EF Core, SQL Server provider, and EF Tools pinned to 10.0.16. |
| `KeinishkataKushta.Data/KeinishkataKushta.Data.csproj` | Entities, `AppDbContext`, migrations, shared date overlap rules; EF Core/SQL Server/Tools 10.0.16. |
| `tests/Availability.Tests/` | Separate .NET 10 Web SDK harness and isolated calendar preview; references Web; not in the solution. |
| `tests/GalleryUpload.Tests/` | Separate .NET 10 harness referencing Web and EF Core SQLite 10.0.16; not in the solution. |
| `tests/*.test.cjs` | Dependency-free Node test suites for public interactions and the admin gallery editor. |

The EF Core SQL Server provider resolves `Microsoft.Data.SqlClient` 6.1.8 transitively. Use `dotnet-ef` 10.0.16 for manual development migration commands. Production SQL Server connectivity and certificate validation require staging verification.

Bundled frontend file headers identify Bootstrap 5.1.0, jQuery 3.6.0, jQuery Validation 1.22.1, and Unobtrusive Validation 4.0.0. These assets live under `wwwroot/lib`. Public layout requests Playfair Display and Plus Jakarta Sans from Google Fonts with local fallback font stacks.

## Request and startup flow

`Program.cs` registers MVC, scoped `AppDbContext` using SQL Server, cookie authentication, the role-based `AdminOnly` policy, `IPasswordHasher<AdminUser>`, and an IP-partitioned login limiter. Controllers directly query EF and build view models; there is no separate application service/repository layer or SPA/API project.

Before accepting requests, startup calls `Database.MigrateAsync()` then `AdminAccountSeeder.SeedAsync()`. The latter reads the optional `AdminSeed:Username` and `AdminSeed:Password` keys and creates the configured normalized username if absent. It is not limited to Development or to an empty admin table. No default account is embedded in this helper. Treat startup as a potentially database-writing operation.

Production middleware uses `/Home/Error` and HSTS, followed by HTTPS redirection, static files, routing, rate limiting, authentication, and authorization. Routes are `{area:exists}/{controller=Home}/{action=Index}/{id?}` then `{controller=Home}/{action=Index}/{id?}`. Room details additionally use the attribute route `/Rooms/{slug}`; setup uses `/Admin/Setup`.

Typical request: route -> controller -> EF query/projection -> view model -> Razor view/public or admin layout -> HTML. Calendar fetch requests return the `_Calendar` partial through the same public controller. Static uploads are served by the static-file middleware.

## Complete source structure map

| Directory/file group | Inventory |
| --- | --- |
| Public controllers | `Home`, `Rooms`, `Gallery`, `Places`, `Availability`, `Language` (each suffixed `Controller.cs`). |
| `Views/Home` | `Index`, `Contact`, `Privacy`. |
| `Views/Rooms`, `Gallery`, `Places` | Rooms `Index`/`Details`; Gallery `Index`; Places `Index`. |
| `Views/Availability` | `Index`, `_Calendar`. |
| `Views/Shared` | `_Layout`, `_RoomCard`, `_ValidationScriptsPartial`, `Error`, plus `_Layout.cshtml.css`. |
| Razor setup | Public and Admin each have `_ViewImports.cshtml` and `_ViewStart.cshtml`. |
| Public `Models` | `HomeIndexViewModel`, `RoomCardViewModel`, `RoomDetailsViewModel`/`RoomImageViewModel`, `PropertyGalleryViewModel`/`PropertyGalleryImageViewModel`, `NearbyPlaceViewModel`, `ContactFormViewModel`, `ErrorViewModel`, `AvailabilityViewModel` and `BlockedNights`/`CalendarDay`/`CalendarMonth` records. |
| Admin controllers | `Account`, `Home`, `Room` (singular), `Gallery`, `ContactMessages`, `Availability`, `Language`. |
| Admin views | Account `Login`/`Setup`/`AccessDenied`; Home `Index`; Room `Index`/`Create`/`Edit`/`Delete`/`_Fields`; Gallery `Index`/`Property`/`_CaptionEditor`/`_ImageCaptions`/`_ImagePosition`; ContactMessages `Index`/`Details`; Availability `Index`/`Form`/`Delete`; Shared `_Layout`, `_LanguageSelector` and `_AdminValidationScripts`. |
| Admin `Models` | `AdminLoginViewModel`, `AdminSetupViewModel`, `RoomFormViewModel`, `RoomListItemViewModel`, `AvailabilityFormViewModel`, `GalleryUploadViewModel`, `GalleryIndexViewModel` and image list/position/caption models; `PropertyGalleryViewModels.cs` holds property index/upload models. |
| `Infrastructure` | `SiteText` (BG/EN dictionary and language selection), `SiteContact` (public contact/social/map constants), `CurrencyText` (display formatting), `AvailabilityCalendar` (Sofia-local date and calendar construction), `AdminAccountSeeder`. |
| Static CSS/JS | `site.css` and `site.js`; `availability.css` and `availability.js`; `admin.css`, `admin.js` and `admin-gallery-captions.js`. |
| Assets | `images/branding/keinishkata-logo.png`, `hero-clean.png`, `hero-image.png`; `images/social/facebook.svg`, `instagram.svg`, `LICENSE.txt`; `favicon.ico`; licensed libraries under `wwwroot/lib`. |
| Runtime storage | Generated files under `wwwroot/uploads/rooms/{roomId}/{fileName}` and `wwwroot/uploads/property/{fileName}`; ignored by Git. No upload content or live database inventory was audited. |
| Configuration/tooling | `Program.cs`, safe `appsettings.example.json`, `Properties/launchSettings.json`, solution/project files, `.gitignore`, `.gitattributes`; local `.vs`/`.codex-build` are tooling/build artifacts. No checked-in CI workflow was found under `.github`. |
| Existing documentation | `README.md`, `AVAILABILITY.md`, `SOCIAL-ICONS.md`, `docs/GALLERY-ORDERING.md`, `docs/ENGLISH-CONTENT.md`; preserved unchanged by this audit. |

## Implemented public functionality

| Controller / principal URL | Current behavior |
| --- | --- |
| Home `/` | Branded hero, quick contact links, published-room count, maximum individual room capacity, minimum nightly room price; up to three published rooms ordered by price; introduction, stay highlights, nearby guide, enquiry links. Summary capacity is not total house capacity. |
| Rooms `/Rooms`, `/Rooms/{slug}` | Published rooms ordered by price, euro prices, capacity, descriptions, cover fallback; details return 404 for absent/unpublished rooms and show ordered photos plus availability/contact links. |
| Gallery `/Gallery` | House/grounds images (`RoomId == null`) in saved order with captions and lightbox. |
| Places `/Places` | The controller selects six bilingual entries from its in-code catalogue. Cards include local responsive WebP photos and optional driving estimates, Google Maps directions, a named walk, visit duration and sightseeing stops. The departure address and optional origin Place ID are configurable. See the [content inventory](docs/NEARBY-PLACES-PHASE41.md) and [photographs and directions](docs/NEARBY-PLACES-PHASE42.md). |
| Home `/Home/Contact` | Phone/email/map links; required name, email and message, optional phone; DataAnnotations validation and antiforgery POST; saves `ContactMessage`, redirects with success feedback. No email dispatch. |
| Availability `/Availability?month=yyyy-MM` | Current month plus following 11 months allowed, two months rendered except final boundary; CSS shows one on phones; available/occupied/maintenance/past states; only dates and kind projected publicly. AJAX fragment navigation, no-store, native-link fallback. No date selection or booking submission. |
| Language `/Language/Set` | BG/EN one-year `kk_lang` cookie and local-only return redirect. `SiteText` gives a nonempty `lang` query priority over the cookie, then defaults to BG. Optional English room/caption fields fall back independently to originals. |
| Home `/Home/Privacy`, `/Home/Error` | Privacy is the scaffold placeholder; error view carries request ID and disables caching. Privacy is not linked in the public footer. |

`site.js` supports opening/closing gallery dialogs, cyclic arrow-key navigation, swipe gestures, single-photo handling, focus trapping/restoration, Escape, and reduced-motion-aware room-photo animation. Room details advance on photo click; property gallery has visible previous/next buttons. `availability.js` delegates navigation, guards concurrent clicks, uses fetch with a 15-second abort, restores focus and retains the old month on failure. No frontend framework is required.

## Implemented administrative functionality

All content controllers require `AdminOnly`; mutation endpoints use POST and antiforgery validation.

| Controller / URL prefix | Inventory |
| --- | --- |
| Account `/Admin/Account` | Login, logout POST, access-denied page; password hash verification/rehash; inactive-account check; five failed attempts trigger 15-minute lockout. Login/setup POST limit: ten requests per remote IP per minute. |
| Account `/Admin/Setup` | Initial account creation only in Development, from loopback, when no admin exists; username rules and password length/complexity/confirmation validation. |
| Home `/Admin` | Localized dashboard entry point. |
| Language `/Admin/Language/Set` | Antiforgery-protected POST for the persistent admin display preference. |
| Room `/Admin/Room` | List, create, edit, publish/unpublish, delete with confirmation; bilingual name/description, capacity, euro price, editable unique slug. Slug normalization trims, lowercases and joins spaces; no general transliteration. |
| Gallery `/Admin/Gallery?roomId=...` and `/Admin/Gallery/Property` | Separate room/property lists; batch uploads (1-20 JPG/JPEG/PNG/WebP files, each 1 byte-5 MB, request/form limits 105 MiB); GUID filenames; shared bilingual batch captions; existing-caption editing; numeric positions; room cover selection; deletion. Failed batch copy/database save attempts clean up newly written files. |
| ContactMessages `/Admin/ContactMessages` | Newest-first list, Sofia-local timestamps, details, mailto link, deletion with browser confirmation. `IsProcessed` badges exist, but there is no action to mark a message processed or reply within the app. |
| Availability `/Admin/Availability` | Upcoming/current entries or `history=true` showing all entries; create/edit/save/delete reservations or maintenance, private rooms-used/notes; exclusive departure validation, serializable overlap check, SQL deadlock/constraint feedback, row-version checks for stale edits/deletes. |

Authentication uses a custom `AdminUser` entity and ASP.NET password hasher, not the full Identity account-management UI. Cookie is HttpOnly, Secure Always, SameSite Strict, with 30-minute sliding expiry. No password-reset/change UI, account management UI, MFA, payment, guest account, booking engine, or platform synchronization was found.

### Administration localization (Phase 03)

The 8 December 2026 audit started from a clean `feature/website-redesign` at
`0a71e89`. At the time the app targeted .NET 8. It uses MVC Area metadata for admin,
including the attribute-routed setup page. The admin interface used a mix of
English literals, Bulgarian account text, and public `SiteText` calls for
availability. There was no request localization middleware or `.resx` convention.
The public site resolves `lang`, then `kk_lang`, through `SiteText`. Its month
grid uses `bg-BG` and `en-GB`, while its euro display uses `en-IE` for English
number formatting. The admin adopts the calendar's `en-GB` convention.

- **Preference.** Use **BG** or **EN** in the admin header, including on login,
  setup and access-denied pages. `POST /Admin/Language/Set` validates
  antiforgery and accepts only `bg-BG` and `en-GB`. Bulgarian is the fallback
  for missing and unsupported values. The host-only
  `.Keinishkata.AdminCulture` cookie is Secure, HttpOnly, SameSite=Lax, and
  persists for 365 days. Its path covers the application's path base so
  case-insensitive Admin routes work consistently. Switching redirects to an
  admin URL inside that path base and retains the query, for example
  `history=true`. Invalid destinations go to the dashboard. The anonymous
  endpoint writes only the language preference. Protected actions still
  require the existing admin role.
- **Request scope.** After routing and before rate limiting, authentication,
  authorization and MVC, `Areas/Admin/AdminLocalization.cs` uses ASP.NET
  request localization on endpoints in the Admin Area. Unmatched `/Admin`
  URLs also get localized status responses. Both formatting and UI cultures
  come from the admin cookie. Public parameters, preferences and browser
  languages never participate in that decision. The public pipeline keeps
  its existing `SiteText` behavior.
- **Resources.** Add each UI key to `Areas/Admin/AdminText.resx` (neutral
  Bulgarian) and `AdminText.en-GB.resx`. Use `AdminText.Get` for Razor and
  controller text and argument placeholders for whole sentences. Admin
  model display names and explicit validation messages use the same keys
  through MVC DataAnnotations localization. Keep binders and client rules
  tied to the same field names. Pass JavaScript text through Razor-encoded
  data attributes and use `textContent` for output. Keep stored content,
  field names, enum values, routes and technical logs outside the resources.
- **Calendar and forms.** Admin manages current/upcoming and historical
  entries through MVC lists and native date controls. Those controls post
  ISO date-only values. The default room-use description for new forms
  follows the admin language. Previously saved descriptions display as
  entered. Availability uses Sofia-local calendar dates and
  retains the exclusive departure day, overlap checks and row versions.
  The public month grid is first-party Razor plus `availability.js`, with
  no third-party calendar library. Its month names, weekdays, Today,
  navigation, statuses and fetch feedback still follow the public language.
  Prices use HTML number inputs and MVC's invariant form field marker.
  The range limits are invariant, and the admin lists format amounts using
  the current culture. The existing vendored jQuery validation scripts
  receive translated messages from MVC.
- **Inquiries.** The original Contact implementation and the current
  `HomeController.Contact` write `DateTime.UtcNow`, as does the entity
  initializer. SQL Server maps the column to `datetime2` with no default
  or converter. Since it drops `DateTime.Kind`, a value read as
  `Unspecified` from this column represents the stored UTC clock value.
  Both views convert that value to `Europe/Sofia` with `TimeZoneInfo` at
  render time, and emit the offset in the HTML `time` attribute. The
  visible format follows the admin culture. Values written outside the
  application could not be verified. No stored data was inspected.
- **Owner review.** On disposable development data, check both languages
  at 320, 375, 768, 1024 and 1440 CSS pixels, keyboard focus, 200% zoom,
  400% reflow, and reduced motion. Check new and retained cookies in a real
  browser, login/logout and access-denied redirects, room decimal entry
  with the browser's locale, photo upload/reorder/cover/captions and
  delete confirmations, and long or empty content with missing images.
  Check availability creation, editing and deletion against disposable
  SQL Server and the public calendar's offline retry and native links.
  The browser controls the date picker, file picker, confirmation button
  labels and unsaved-page warning. Switching reloads the destination.
  The gallery retains its native warning before navigating away from
  unsaved captions. See [DEVLOG](DEVLOG.md) for executed checks.

### Responsive administration (Phase 2)

The inquiry, availability and room lists share their existing server-side models
between semantic desktop tables and labeled mobile record cards. Typed
page-specific partials share the existing actions and repeated date/status/cover
rendering. The layout uses the bundled Bootstrap Collapse, with a no-JS-visible
navigation fallback; the gallery caption editor and all editing forms stay
single-instance. Cards are used below 992px for inquiries and availability,
below 1200px for rooms; the navbar collapses below 1200px. The owner accepted
MOB-01 through MOB-04 on 31 December 2026 after manual functional and visual
review. All 97 automated checks and 184 Edge layout cases passed in the
implementation verification. The isolated preview and verification limitations
are recorded in [Responsive administration](docs/ADMIN-RESPONSIVENESS.md).
The controller contracts, authorization, antiforgery, storage and schema are unchanged.

## Data model and migration history

`AppDbContext` exposes five sets:

| Entity | Persistence and constraints |
| --- | --- |
| `Room` | Default/English name and description, unique required slug, capacity, `decimal(10,2)` euro price, publication flag, collection of images. |
| `GalleryImage` | Filename, optional bilingual captions, cover flag, integer `SortOrder`, optional room FK; null FK denotes property gallery. Filtered unique index allows at most one cover per non-null room. Ordering uses `SortOrder`, then descending ID. |
| `ContactMessage` | Required name/email/message, optional phone, UTC creation time, processed flag. |
| `AdminUser` | Unique normalized username, password hash, active flag, failed count, UTC lockout/creation/login times. |
| `AvailabilityBlock` | Arrival/departure `DateOnly`, Reservation/Maintenance enum, private notes and rooms-used text, SQL rowversion; date/kind check constraints and arrival/departure index. No FK to Room: every entry blocks the entire property. |

The optional GalleryImage -> Room FK has no cascade-delete action in the initial migration; room deletion does not explicitly delete photos or their files. Treat deletion with attached images as an integration-test requirement, not guaranteed cleanup.

Existing migrations, in order (timestamps are identifiers, not proof of implementation dates):

1. `20260120200347_Initial`: rooms, gallery images, contact messages and optional room FK.
2. `20260129180425_AddUniqueRoomSlug`: unique slug index.
3. `20260430194241_AddUniqueGalleryCoverPerRoom`: filtered unique cover index.
4. `20260803180000_AddAdminAuthenticationAndEuroPrices`: admin users and SQL conversion of existing prices to euros.
5. `20260918161952_AddPropertyAvailability`: blocks, checks, index and rowversion.
6. `20261010120000_AddGalleryImageOrdering`: sort column and per-gallery backfill preserving prior order.
7. `20261010130000_AddEnglishContent`: optional English room fields and image captions.

Designer metadata exists alongside migrations except the admin/euro migration, which declares context/migration attributes directly. `AppDbContextModelSnapshot.cs` records the latest model. Applied migration state was not inspected. Do not replay the price conversion manually.

## Operational boundaries and verification

Configuration uses `ConnectionStrings:DefaultConnection` and optional admin seed keys through ASP.NET configuration providers. See README for local setup; keep values in local secrets/environment configuration. Upload files require persistent storage and coordinated database/file backups; they are not contained in database rows or source control.

Source review and the checks recorded in [DEVLOG.md](DEVLOG.md) do not establish production readiness. Real SQL Server staging, production login and session behavior, storage permissions, deployment/proxy behavior, and accessibility with assistive technology remain unverified. Phase 2's synthetic Edge layout results and owner acceptance do not establish physical-device, actual browser zoom or independent Chrome coverage. Risks and proposed work are in [DESIGN.md](DESIGN.md) and [ROADMAP.md](ROADMAP.md).
