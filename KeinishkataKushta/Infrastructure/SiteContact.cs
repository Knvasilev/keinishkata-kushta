namespace KeinishkataKushta.Infrastructure
{
    public static class SiteContact
    {
        public const string PhoneDisplay = "088 805 1315";
        public const string PhoneHref = "tel:+359888051315";
        public const string Email = "kkdaben2000@gmail.com";
        public const string FacebookUrl = "https://www.facebook.com/profile.php?id=61579899033493";
        public const string InstagramUrl = "https://www.instagram.com/keinishkatahouse/";
        public const string MapsUrl = "https://www.google.com/maps/search/?api=1&query=Zahari+Stoyanov+30%2C+Daben%2C+Bulgaria";
        public const string DirectionsOrigin = "Кейнишката къща, ул. Захари Стоянов 30, с. Дъбен, община Луковит, България";

        public static string DrivingDirections(IConfiguration configuration, string arrivalCoordinates)
        {
            var origin = configuration["Places:DirectionsOrigin"];
            var parameters = new Dictionary<string, string?>
            {
                ["api"] = "1",
                ["origin"] = string.IsNullOrWhiteSpace(origin) ? DirectionsOrigin : origin.Trim(),
                ["destination"] = arrivalCoordinates,
                ["travelmode"] = "driving"
            };
            var placeId = configuration["Places:DirectionsOriginPlaceId"];
            if (!string.IsNullOrWhiteSpace(placeId))
                parameters["origin_place_id"] = placeId.Trim();
            return Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString("https://www.google.com/maps/dir/", parameters);
        }
    }
}
