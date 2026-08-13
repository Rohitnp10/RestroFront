public static class DateTimeHelper
{
    public static string ToRelativeTime(DateTime dateTime)
    {
        var now = DateTime.UtcNow;
        var diff = now - dateTime.ToUniversalTime();

        if (diff.TotalSeconds < 60)
            return "Just now";

        if (diff.TotalMinutes < 60)
            return $"{(int)diff.TotalMinutes} minute{Plural(diff.TotalMinutes)} ago";

        if (diff.TotalHours < 24)
            return $"{(int)diff.TotalHours} hour{Plural(diff.TotalHours)} ago";

        if (diff.TotalDays < 2)
            return "Yesterday";

        if (diff.TotalDays < 7)
            return $"{(int)diff.TotalDays} days ago";

        if (diff.TotalDays < 30)
            return $"{(int)(diff.TotalDays / 7)} week{Plural(diff.TotalDays / 7)} ago";

        if (diff.TotalDays < 365)
            return $"{(int)(diff.TotalDays / 30)} month{Plural(diff.TotalDays / 30)} ago";

        return $"{(int)(diff.TotalDays / 365)} year{Plural(diff.TotalDays / 365)} ago";
    }

    private static string Plural(double value)
    {
        return value >= 2 ? "s" : "";
    }

    public static string ToShortDateTime(DateTime dateTime)
    {
        return dateTime.ToString("dd MMM yyyy hh:mm tt");
    }

    public static string ToDateOnly(DateTime dateTime)
    {
        return dateTime.ToString("dd MMM yyyy");
    }

    public static string ToTimeOnly(DateTime dateTime)
    {
        return dateTime.ToString("hh:mm tt");
    }
}