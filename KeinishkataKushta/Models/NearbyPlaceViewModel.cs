namespace KeinishkataKushta.Models
{
    public class NearbyPlaceViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Locality { get; set; } = string.Empty;
        public string VisitUrl { get; set; } = string.Empty;
        public string? MapUrl { get; set; }
        public PlacePhoto? Photo { get; set; }
        public bool IsFeatured { get; set; }
        public IReadOnlyList<string> PointsOfInterest { get; set; } = [];
        public DrivingRoute? Drive { get; set; }
        public WalkingRoute? Walk { get; set; }
        public int? SuggestedVisitMinutes { get; set; }
    }

    public record DrivingRoute(string? Destination, decimal? Kilometres, int? Minutes, string? ArrivalCoordinates = null);
    public record PlacePhoto(string Slug, string Alt, string Author, string SourceFile, string License, string LicenseUrl, string? Caption = null);
    public record WalkingRoute(string Name, decimal Kilometres, TrailDistanceType Type);
    public enum TrailDistanceType { OneWay, RoundTrip, Loop }
}
