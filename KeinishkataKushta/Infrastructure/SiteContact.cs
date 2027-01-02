using Microsoft.AspNetCore.WebUtilities;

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
        private const string DirectionsUrl = "https://www.google.com/maps/dir/";

        public static string DrivingDirections(IConfiguration configuration, string arrivalCoordinates)
        {
            var (address, placeId) = HouseMapLocation(configuration);
            var parameters = new Dictionary<string, string?>
            {
                ["api"] = "1",
                ["origin"] = address,
                ["destination"] = arrivalCoordinates,
                ["travelmode"] = "driving",
                ["origin_place_id"] = placeId
            };
            return QueryHelpers.AddQueryString(DirectionsUrl, parameters);
        }

        public static string DirectionsToHouse(IConfiguration configuration)
        {
            var (address, placeId) = HouseMapLocation(configuration);
            return QueryHelpers.AddQueryString(DirectionsUrl, new Dictionary<string, string?>
            {
                ["api"] = "1",
                ["destination"] = address,
                ["destination_place_id"] = placeId
            });
        }

        private static (string Address, string? PlaceId) HouseMapLocation(IConfiguration configuration)
        {
            var address = configuration["Places:DirectionsOrigin"];
            var placeId = configuration["Places:DirectionsOriginPlaceId"];
            return (string.IsNullOrWhiteSpace(address) ? DirectionsOrigin : address.Trim(),
                string.IsNullOrWhiteSpace(placeId) ? null : placeId.Trim());
        }
    }
}
