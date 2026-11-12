// =====================================================================
//  LOCAL TEST STUB ONLY — لا تنسخه إلى المشروع الأساسي.
// =====================================================================
using Bank.Shared.Enums;

namespace Bank.Services.Interfaces.ICertificate;

public interface ICertificateExtractor
{
    Task<CertificateExtractionResult> ExtractAsync(
        byte[] pdfBytes, string? fileName = null, CancellationToken ct = default);
}
