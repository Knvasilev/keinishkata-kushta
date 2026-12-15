using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KeinishkataKushta.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class LanguageController : Controller
{
    // Login, setup and access-denied pages can change only the display preference.
    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public IActionResult Set(string? culture, string? returnUrl)
    {
        Response.Cookies.Append(AdminLocalization.CookieName, AdminLocalization.Normalize(culture), new CookieOptions
        {
            Path = Request.PathBase.Add(new PathString("/")).Value,
            MaxAge = TimeSpan.FromDays(365),
            Expires = DateTimeOffset.UtcNow.AddDays(365),
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            IsEssential = true
        });

        if (returnUrl is not null && Url.IsLocalUrl(returnUrl) && IsAdminReturnPath(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home", new { area = "Admin" });
    }

    private bool IsAdminReturnPath(string url)
    {
        var path = url.Split('?', 2)[0];
        // Admin routes use ASCII segments. Exclude encoded paths and browser path normalization.
        return path.StartsWith('/')
            && !path.Contains("//", StringComparison.Ordinal)
            && !path.Any(character => character is '%' or '\\' or '#' || char.IsControl(character))
            && !path.Split('/').Any(segment => segment is "." or "..")
            && new PathString(path).StartsWithSegments(Request.PathBase.Add(AdminLocalization.AreaPath));
    }
}
