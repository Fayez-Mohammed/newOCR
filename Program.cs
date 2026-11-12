#pragma warning disable CS0618
using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Bank.Services.Implementations.CertificateServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

Console.OutputEncoding = Encoding.UTF8;

var projectDir = FindProjectDir();
var outDir = Path.Combine(projectDir, "out");
Directory.CreateDirectory(outDir);

var tessDir = Environment.GetEnvironmentVariable("TESSDATA_DIR")
              ?? Path.Combine(projectDir, "tessdata");

var pdfs = new List<string>();
foreach (var p in args.Length > 0 ? args.ToList() : new List<string> { projectDir })
{
    if (File.Exists(p)) pdfs.Add(p);
    else if (Directory.Exists(p)) pdfs.AddRange(Directory.GetFiles(p, "*.pdf"));
}
if (pdfs.Count == 0) { Console.WriteLine("No PDF files found."); return; }

var configuration = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?>
    {
        ["Certificates:TessdataPath"] = tessDir,
        ["Certificates:OcrEngineCount"] = Environment.GetEnvironmentVariable("OCR_ENGINE_COUNT") ?? "2",
        ["Certificates:DebugCrops"] = Environment.GetEnvironmentVariable("OCR_DEBUG_CROPS") ?? "false",
        ["Certificates:DebugCropsPath"] =
            Environment.GetEnvironmentVariable("OCR_DEBUG_CROPS_DIR")
            ?? Path.Combine(projectDir, "debug-crops")
    })
    .Build();

using var extractor = new CertificateExtractor(configuration, NullLogger<CertificateExtractor>.Instance);

var jsonOpts = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

foreach (var pdf in pdfs)
{
    var stopwatch = Stopwatch.StartNew();
    Console.WriteLine("stopwatch started");
    var fileName = Path.GetFileName(pdf);
    var name = Path.GetFileNameWithoutExtension(pdf);
    Console.WriteLine($"\n=============== {fileName} ===============");

    try
    {
        var bytes = await File.ReadAllBytesAsync(pdf);
        var sw = Stopwatch.StartNew();
        var result = await extractor.ExtractAsync(bytes, fileName);
        sw.Stop();

        Console.WriteLine($"[{result.Provider}] plate={result.PlateLetters}{result.PlateDigits} " +
                          $"lessor={result.Lessor} review={result.NeedsReview} time={sw.ElapsedMilliseconds}ms");
      stopwatch.Stop();
        Console.WriteLine($"stopwatch stopped: {stopwatch.ElapsedMilliseconds}ms");
        File.WriteAllText(
            Path.Combine(outDir, name + ".result.json"),
            JsonSerializer.Serialize(result, jsonOpts),
            Encoding.UTF8);
    }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
        Console.WriteLine($"  ERROR: {ex.Message}");
        File.WriteAllText(
            Path.Combine(outDir, name + ".error.json"),
            JsonSerializer.Serialize(new
            {
                file = fileName,
                error = ex.Message,
                type = ex.GetType().Name
            }, jsonOpts),
            Encoding.UTF8);
    }
}

Console.WriteLine($"\nDone. Details in: {outDir}");

static string FindProjectDir()
{
    var dir = new DirectoryInfo(AppContext.BaseDirectory);
    while (dir != null && dir.GetFiles("*.csproj").Length == 0) dir = dir.Parent;
    return dir?.FullName ?? Directory.GetCurrentDirectory();
}
