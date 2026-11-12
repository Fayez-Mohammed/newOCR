// =====================================================================
//  LOCAL TEST STUBS ONLY
//  هذه الملفات موجودة فقط لتشغيل مشروع الـ CLI المنعزل.
//  لا تنسخها إلى المشروع الأساسي (الأنواع الحقيقية موجودة هناك بالفعل).
// =====================================================================
namespace Bank.Shared.Enums;

public enum CertificateProvider
{
    Tawtheeq,
    Sijil
}

public sealed record CertificateExtractionResult(
    CertificateProvider Provider,
    string PlateLetters,
    string? PlateDigits,
    string? PlateNormalized,
    string? Make,
    string? Model,
    string? Color,
    string? Lessor,
    bool NeedsReview,
    IReadOnlyList<string> Reasons);
