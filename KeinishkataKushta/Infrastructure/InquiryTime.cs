namespace KeinishkataKushta.Infrastructure;

public static class InquiryTime
{
    public static DateTimeOffset InSofia(DateTime storedUtc)
    {
        // SQL Server datetime2 drops Kind. All repository writers persist UTC clock values.
        if (storedUtc.Kind == DateTimeKind.Local)
            throw new ArgumentException("Expected a UTC inquiry timestamp.", nameof(storedUtc));

        return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(new DateTimeOffset(storedUtc, TimeSpan.Zero), "Europe/Sofia");
    }
}
