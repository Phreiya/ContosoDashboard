namespace ContosoDashboard.Services;

public static class DocumentConstants
{
    public const long MaxFileSizeBytes = 25 * 1024 * 1024;

    public static readonly IReadOnlyDictionary<string, IReadOnlySet<string>> AllowedTypes =
        new Dictionary<string, IReadOnlySet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["pdf"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/pdf" },
            ["doc"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/msword" },
            ["docx"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
            ["xls"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/vnd.ms-excel" },
            ["xlsx"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
            ["ppt"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/vnd.ms-powerpoint" },
            ["pptx"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "application/vnd.openxmlformats-officedocument.presentationml.presentation" },
            ["txt"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "text/plain" },
            ["jpg"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "image/jpeg" },
            ["jpeg"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "image/jpeg" },
            ["png"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "image/png" }
        };
}
