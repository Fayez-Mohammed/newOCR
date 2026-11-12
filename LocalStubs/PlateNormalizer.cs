// =====================================================================
//  LOCAL TEST STUB ONLY — لا تنسخه إلى المشروع الأساسي.
// =====================================================================
using System.Text;

namespace Bank.Services.HangFireJobs;

public static class PlateNormalizer
{
    public static string Normalize(string? plate)
    {
        if (string.IsNullOrWhiteSpace(plate)) return string.Empty;

        var sb = new StringBuilder(plate.Length);
        foreach (var raw in plate.Trim().ToUpperInvariant())
        {
            if (char.IsWhiteSpace(raw) || raw is '-' or '_' or '.' or ':') continue;

            sb.Append(raw switch
            {
                'أ' or 'إ' or 'آ' => 'ا',
                'ى' => 'ي',
                'ة' => 'ه',
                _ => raw
            });
        }

        return sb.ToString();
    }
}
