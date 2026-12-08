using System.Diagnostics;
using KeinishkataKushta.Data;
using KeinishkataKushta.Data.Entities;
using KeinishkataKushta.Models;
using KeinishkataKushta.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace KeinishkataKushta.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext db, ILogger<HomeController> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var english = SiteText.Lang(HttpContext) == "en";
            var publishedRooms = _db.Rooms
                .AsNoTracking()
                .Where(r => r.IsPublished);

            var summary = await publishedRooms
                .GroupBy(_ => 1)
                .Select(group => new
                {
                    TotalRooms = group.Count(),
                    MaxRoomCapacity = group.Max(room => room.Capacity),
                    StartingPricePerNight = group.Min(room => room.PricePerNight)
                })
                .SingleOrDefaultAsync();

            var rooms = await publishedRooms
                .OrderBy(r => r.PricePerNight)
                .Select(r => new RoomCardViewModel
                {
                    Id = r.Id,
                    Name = english && !string.IsNullOrEmpty(r.NameEn) ? r.NameEn : r.Name,
                    Slug = r.Slug,
                    Description = english && !string.IsNullOrEmpty(r.DescriptionEn) ? r.DescriptionEn : r.Description,
                    Capacity = r.Capacity,
                    PricePerNight = r.PricePerNight,
                    CoverFileName = r.GalleryImages
                        .Where(g => g.IsCover)
                        .Select(g => g.FileName)
                        .FirstOrDefault()
                        ?? r.GalleryImages
                            .OrderBy(g => g.SortOrder)
                            .ThenByDescending(g => g.Id)
                            .Select(g => g.FileName)
                            .FirstOrDefault()
                })
                .ToListAsync();

            return View(new HomeIndexViewModel
            {
                FeaturedRooms = rooms,
                TotalRooms = summary?.TotalRooms ?? 0,
                MaxRoomCapacity = summary?.MaxRoomCapacity ?? 0,
                StartingPricePerNight = summary?.StartingPricePerNight ?? 0
            });
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Translate the annotation keys without clearing attempted values or field state.
                foreach (var entry in ModelState.Values)
                {
                    for (var index = 0; index < entry.Errors.Count; index++)
                    {
                        var error = entry.Errors[index];
                        var message = SiteText.T(HttpContext, error.ErrorMessage);
                        if (message != error.ErrorMessage)
                        {
                            entry.Errors[index] = new ModelError(message);
                        }
                    }
                }
                return View(model);
            }

            _db.ContactMessages.Add(new ContactMessage
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Message = model.Message,
                CreatedUtc = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();

            TempData["ContactSuccess"] = true;
            var queryLanguage = Request.Query["lang"].FirstOrDefault();
            return string.IsNullOrWhiteSpace(queryLanguage)
                ? RedirectToAction(nameof(Contact))
                : RedirectToAction(nameof(Contact), new { lang = SiteText.Lang(HttpContext) });
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
