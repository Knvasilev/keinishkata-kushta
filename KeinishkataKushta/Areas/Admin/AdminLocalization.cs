using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Resources;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace KeinishkataKushta.Web.Areas.Admin;

public static class AdminText
{
    private static readonly ResourceManager Resources = new(typeof(AdminText));

    public static string Get(string key, params object[] arguments)
    {
        var text = Resources.GetString(key) ?? key;
        return arguments.Length == 0 ? text : string.Format(CultureInfo.CurrentCulture, text, arguments);
    }
}

public static class AdminLocalization
{
    public const string CookieName = ".Keinishkata.AdminCulture";
    public const string Bulgarian = "bg-BG";
    public const string English = "en-GB";
    public static readonly PathString AreaPath = new("/Admin");

    public static string Normalize(string? culture) =>
        string.Equals(culture, English, StringComparison.OrdinalIgnoreCase) ? English : Bulgarian;

    public static IMvcBuilder AddAdminLocalization(this IMvcBuilder mvc)
    {
        mvc.Services.AddLocalization();
        return mvc
            .AddMvcOptions(options => options.ModelMetadataDetailsProviders.Add(new AdminBindingMessages()))
            .AddDataAnnotationsLocalization(options =>
            {
                options.DataAnnotationLocalizerProvider = (type, factory) =>
                    IsAdminModel(type) ? factory.Create(typeof(AdminText)) : null!;
            });
    }

    public static IApplicationBuilder UseAdminLocalization(this IApplicationBuilder app)
    {
        var options = new RequestLocalizationOptions()
            .SetDefaultCulture(Bulgarian)
            .AddSupportedCultures(Bulgarian, English)
            .AddSupportedUICultures(Bulgarian, English);

        options.RequestCultureProviders =
        [
            new CustomRequestCultureProvider(context => Task.FromResult<ProviderCultureResult?>(
                new ProviderCultureResult(Normalize(context.Request.Cookies[CookieName]))))
        ];
        options.ApplyCurrentCultureToResponseHeaders = true;

        var environment = app.ApplicationServices.GetRequiredService<IWebHostEnvironment>();
        return app.UseWhen(IsAdminRequest, admin =>
        {
            admin.UseRequestLocalization(options);
            if (!environment.IsDevelopment())
            {
                admin.UseExceptionHandler(error => error.Run(context =>
                    WriteMessage(context, "UnexpectedError")));
            }

            admin.UseStatusCodePages(context =>
            {
                var response = context.HttpContext.Response;
                var key = response.StatusCode switch
                {
                    StatusCodes.Status400BadRequest => "BadRequest",
                    StatusCodes.Status404NotFound => "NotFound",
                    StatusCodes.Status405MethodNotAllowed => "BadRequest",
                    _ => null
                };
                return key is null ? Task.CompletedTask : WriteMessage(context.HttpContext, key);
            });
        });
    }

    public static Task WriteMessage(HttpContext context, string key)
    {
        context.Response.ContentType = "text/plain; charset=utf-8";
        return context.Response.WriteAsync(AdminText.Get(key));
    }

    private static bool IsAdminRequest(HttpContext context)
    {
        var action = context.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        return action is null
            ? context.Request.Path.StartsWithSegments(AreaPath)
            : action.RouteValues.TryGetValue("area", out var area)
                && string.Equals(area, "Admin", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsAdminModel(Type type) => type.Namespace == typeof(Models.RoomFormViewModel).Namespace;

    private sealed class AdminBindingMessages : IBindingMetadataProvider
    {
        public void CreateBindingMetadata(BindingMetadataProviderContext context)
        {
            if (context.Key.ContainerType is not { } type || !IsAdminModel(type)
                || context.BindingMetadata.ModelBindingMessageProvider is not { } messages)
                return;

            var hasDisplayName = context.Attributes.OfType<DisplayAttribute>().Any();
            messages.SetValueMustNotBeNullAccessor(_ => AdminText.Get("ValidationMissingValue"));
            messages.SetValueIsInvalidAccessor(_ => AdminText.Get("ValidationInvalidValue"));
            messages.SetAttemptedValueIsInvalidAccessor((_, field) => InvalidField(field));
            messages.SetUnknownValueIsInvalidAccessor(InvalidField);
            messages.SetValueMustBeANumberAccessor(field => AdminText.Get("ValidationNumber", field));

            string InvalidField(string field) => hasDisplayName
                ? AdminText.Get("ValidationInvalidField", field)
                : AdminText.Get("ValidationInvalidValue");
        }
    }
}
