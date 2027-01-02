# Phase 2 — Responsive administration

## Scope and baseline

Implementation approved on 28 December 2026 for MOB-01 through MOB-04 and
closely related form/gallery usability. Started on `feature/website-redesign`,
HEAD `fc4e0688909d8f1d362933df3800e22f047c7b01`, with clean index and worktree;
the local tracking ref was neither ahead nor behind. No network Git update,
commit or push was performed during implementation. Phase 1's recorded baseline
is 91 passing checks.

On 31 December 2026 the project owner confirmed that manual functional and
visual verification of the administration panel was completed, accepted the
tested layouts and functionality and explicitly approved the Phase 2 local
commit. MOB-01 through MOB-04 are resolved and the breakpoints below are
accepted. Push, deployment and Phase 3 are outside that approval.

## Confirmed causes and changes

| Finding | Previous layout | Responsive implementation |
| --- | --- | --- |
| MOB-01 /Admin/ContactMessages | Six-column table, horizontal scrolling to actions, long email without wrapping | Labeled record cards retain name, Sofia-local date/time, status, email, optional phone and Details/protected Delete. Desktop table keeps all six columns. Details retains the full message with safe wrapping and line breaks. |
| MOB-02 /Admin/Availability | Five-column table with nonwrapping dates and actions | Room-use heading, arrival/departure side by side, kind and grouped actions; current/history tabs, Add and public link stay above/below the list as before. Empty room-use text displays a dash, never an inferred room assignment. |
| MOB-03 /Admin/Room | Eight columns; fixed photo and competing text columns; Bootstrap text-break on names | Readable room heading, proportional cover or existing fallback, slug, ID, capacity, price, publication and Edit/Gallery/Delete on cards. Desktop fixed column proportions prevent a long slug from consuming neighboring columns. |
| MOB-04 all Admin pages | Wrapping navbar with no collapse controls | Bootstrap 5.1 Collapse, localized Menu button, active section, identity, language and logout grouped within the mobile navigation. Links remain visible if JS/Bootstrap is missing. |

Both representations use the existing controller model and ordering. The table
keeps native semantics and scope attributes. Cards use a list, record headings
and visible definition-list field labels. CSS display:none removes the inactive
representation from layout, keyboard focus and the accessibility tree. No
duplicate IDs or nested forms are required. The inquiry list reuses _Sent and
_Status for local date and status; room lists share _RecordCover; each list uses
typed _RecordCard and _RecordActions partials. The inquiry deletion confirmation
still uses the existing delegated admin.js submit handler.

### Breakpoints and layout

- Inquiries and availability use cards below 992px, tables at 992px and wider.
- Rooms use cards below 1200px, tables at 1200px and wider. Eight columns and
  Bulgarian labels make the 1140px Bootstrap xl container the safer starting
  point. Browser checks included 991/992 and 1199/1200px in both languages.
- Navigation uses Bootstrap navbar-expand-xl; collapse is enabled only once
  Bootstrap JS is actually available. The anonymous account pages retain the
  independent language form without a menu toggle.
- Desktop tables have bounded column proportions; mobile cards use two
  short-field columns and full-width long fields. Normal word wrapping is used
  for names, with emergency wrapping for unbroken email, slug or other values.
- Buttons, links styled as buttons, inputs and selects receive approximately
  44px touch targets below xl. The navbar and its language buttons also have
  44px targets. Focus-visible outlines distinguish keyboard focus.
- Login/setup reduce padding below sm. Gallery card grids and property upload
  form reflow at wider breakpoints, gallery photos keep an aspect ratio and
  position actions move to their own row on narrower screens. Gallery caption
  forms, explicit form ownership and control IDs remain single-instance.

All styles are in admin.css; no global overflow hiding, new libraries, image
processing or public stylesheet changes. The single new AdminMenu resource
is present in Bulgarian and English. Existing translation keys and Sofia-local
formatting are reused. The page link uses aria-current=page, while related child
pages indicate the current section with aria-current=location.

### Security and functionality

No production controllers, authorization, data entities, migrations, routing,
availability logic, storage, dependencies or public views were changed.
Booking exclusivity, arrival-inclusive/departure-exclusive rules, serializable
transactions, row versions and private availability fields remain unchanged.
All protected mutations stay POST with antiforgery; the room and availability
Delete links still lead to confirmation pages. Gallery upload, ordering, cover,
caption saving and unsaved-warning contracts are unchanged. Existing BG/EN
preference POST, return destinations and public/administration separation remain.

## Verification commands

Run from the solution directory (restored dependencies required):

```powershell
dotnet build .\KeinishkataKushta.sln --no-restore -m:1 -v:minimal
dotnet build .\KeinishkataKushta.sln --no-restore -c Release -m:1 -v:minimal
dotnet build .\tests\Availability.Tests\Availability.Tests.csproj --no-restore -m:1 -v:minimal -p:OutputPath=bin/Phase2Verification/
dotnet .\tests\Availability.Tests\bin\Phase2Verification\Availability.Tests.dll
dotnet build .\tests\GalleryUpload.Tests\GalleryUpload.Tests.csproj --no-restore -m:1 -v:minimal
dotnet .\tests\GalleryUpload.Tests\bin\Debug\net10.0\GalleryUpload.Tests.dll
node --test tests/*.test.cjs
```

Three new MVC checks exercise both record representations and routes, ordering,
Sofia-local time, labels, optional values, encoding, protected inquiry forms,
unique IDs, navigation markup, empty-state and gallery form ownership.
Three new Node checks exercise progressive enhancement, focus movement and
the existing confirmation behavior. Existing assertions were retained.

Actual results on 28 December 2026:

| Verification | Result |
| --- | --- |
| Debug solution | 0 warnings, 0 errors |
| Release solution | 0 warnings, 0 errors |
| Availability harness | 15/15 |
| GalleryUpload and MVC | 44/44 (41 existing + 3 new) |
| Node suites | 38/38 (35 existing + 3 new) |
| Total | **97/97 (91 existing + 6 new)** |

### Isolated browser fixture

The GalleryUpload harness now accepts an explicit test-only preview mode:

```powershell
dotnet .\tests\GalleryUpload.Tests\bin\Debug\net10.0\GalleryUpload.Tests.dll --admin-preview --contentRoot "$PWD\KeinishkataKushta"
```

Open `http://127.0.0.1:5193/fixture/session?culture=bg-BG` or change the
query to `en-GB`. For signed-out pages add `&signedOut=true`. The fixture
uses the real MVC views/controllers, isolated in-memory SQLite, test-only
sign-in, isolated keys and generated test images in a unique temporary root.
Only the tracked CSS/JS/library directories are served from the project.
Stop the preview with Ctrl+C. This is not a production host or SQL Server
concurrency test; SQLite cannot generate SQL Server row versions.

Optional browser runner (uses already-installed Chromium and Node WebSocket;
no dependency installation):

```powershell
node .\tests\admin-responsive-browser.cjs 'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
```

This runner starts its own fixture, uses a disposable browser profile, measures
CSS viewport and record/cell overflow, card/table visibility, hidden controls,
touch button sizes, focus, menu state and no-JS navigation. It captures synthetic
screenshots in the ignored directory
`tests/GalleryUpload.Tests/bin/AdminResponsiveScreenshots/`. It does not use a
personal browser profile or real guest records.

### Actual browser results

Chrome headless could not create its DevTools session in this environment.
Already installed Microsoft Edge succeeded with the same isolated runner.
The first render revealed that long slugs compressed desktop headers; fixed
column proportions and compact two-column card fields resolved this. A later
real-browser breakpoint focus test exposed that hidden links can lose focus
before the media callback; admin.js now remembers recent header focus and
avoids restoring it after interaction elsewhere.

The final Edge run measured **184 page/viewport/language combinations, zero
failures**: all three list routes at 320, 360, 375, 390, 414, 768, 991, 992,
1024, 1199, 1200, 1280 and 1440px in both languages; the related detail,
create/edit/delete and gallery views at 320, 390, 768, 1024 and 1440px; login
and setup at 320, 390, 768 and 1440px. Verified viewport/record/cell overflow,
correct responsive representation, hidden control visibility, button sizes,
image fit, long values, localized navigation and list rendering. Separate
interaction checks in both languages passed: native Enter opens the menu,
Tab moves into it and between same-record actions, keyboard focus is visible,
close restores focus, breakpoint changes recover focus, reduced-motion
collapse works, and navigation stays visible with browser script disabled.

Screenshots exist in the ignored output directory described above:
`bg-BG-inquiries-390.png`, `bg-BG-rooms-390.png`,
`bg-BG-availability-390.png`, `bg-BG-navigation-open-390.png`,
the three corresponding `en-GB-*-390.png` views, and both languages'
320px and 1440px lists (20 synthetic screenshots total). These use fixtures
with long Bulgarian names, long uninterrupted email/slug values, missing phone
and cover, and two records per list. The measurements do not certify physical
smartphone behavior, screen-reader announcements, browser-controlled pickers,
actual browser zoom or complete write workflows. Owner acceptance is recorded
separately; no additional device, assistive-technology, zoom or workflow
coverage is inferred from it. The MVC tests cover isolated functional behavior
without production data.

## Owner review checklist and acceptance

The owner accepted the tested functionality and responsive layouts on
31 December 2026. The checklist below is retained for reproducible future
review; individual items not specifically reported by the owner are not
recorded as independently verified.

Use the isolated fixture for viewing and disposable development data for
mutations. Never delete or modify actual guest reservations for testing.

- **Navigation:** on a physical smartphone, open/close menu, use every link,
  switch BG/EN and sign out. Verify focus, active section and compact closed header.
- **Contact inquiries:** scan the sender, date, status, email and phone; open
  full details; verify long messages; cancel Delete and then delete a disposable
  inquiry. Confirm chronological ordering and missing phone.
- **Availability:** review both filters, Add/Edit/Delete a disposable period in
  a development SQL Server database; verify dates and kind, validation,
  overlap feedback, row-version behavior and public calendar. See
  [Availability checks](../AVAILABILITY.md). SQLite preview is only for layout.
- **Rooms:** scan IDs, names, photos, slugs, prices, capacity and publication;
  walk through Create/Edit/Gallery/Delete using a disposable room. Test long
  names, missing/broken covers and multiple records.
- **House/room galleries:** pick sample files, reorder, change cover where
  applicable, edit/save captions, verify unsaved warning and cancel deletion.
  Keep the two gallery orders independent.
- **Forms/account:** use phone keyboard, date and file pickers; verify error
  messages and Save/Cancel; test login, Logout, setup where applicable and
  signed-out authorization. Test fixture setup only with temporary credentials.
- **Both languages and desktop:** repeat at 320, 360, 375, 390, 414, 768, 1024,
  1280, 1440px and around 992/1200. Check landscape, 200% zoom, 400% reflow,
  physical touch, keyboard-only navigation, screen-reader labels and reduced motion.
- **Public regression:** public BG/EN, published room URLs, galleries, enquiry
  form, calendar navigation and offline recovery remain functional.

## Remaining production readiness

Phase 2 acceptance does not establish production readiness. Real SQL Server
staging checks remain outstanding for certificate validation, migration
discovery and execution, queries, transactions, concurrent availability
changes and row-version conflicts. Production infrastructure, HTTPS/proxy
behavior, key persistence, storage permissions, backups and recovery, and a
full deployment security review remain separate work. Other audit findings,
privacy/retention decisions, inquiry notifications and Booking.com synchronization
are outside Phase 2. No deployment, real database or persistent upload changes
were performed in this phase.

Approved local commit message:
`fix(admin): improve responsive layout and mobile usability`.
