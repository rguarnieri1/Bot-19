using Newtonsoft.Json;
using YFSharp;

namespace BotCripto.Services;

// Nome del titolo (colonna NomeTitolo) preso dalle quotazioni di Yahoo Finance: una richiesta per più simboli.
// I nomi trovati vengono salvati in una cache su disco condivisa dai bot USA 11-16 e italiani 17-20
// (%LOCALAPPDATA%\BotIsin\nomi_cache.json): ogni simbolo viene chiesto a Yahoo una sola volta.
// Se la richiesta fallisce le righe vengono salvate senza nome e si riprova al ciclo successivo.
public static class NomeTitoloService
{
    public const int MaxLength = 200;
    private const int ChunkSize = 100;

    private static readonly object Sync = new();
    private static readonly string CacheFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BotIsin", "nomi_cache.json");

    private static Dictionary<string, string> _cache = new(StringComparer.OrdinalIgnoreCase); // simbolo -> nome
    private static bool _loaded;

    // Nome già in cache (null se non ancora scaricato). Usato da BotDbContext prima di ogni salvataggio.
    public static string? GetCached(string? symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol)) return null;
        EnsureLoaded();
        lock (Sync)
            return _cache.TryGetValue(symbol, out var name) ? name : null;
    }

    // Scarica da Yahoo i nomi dei simboli che non sono ancora in cache.
    public static async Task PrefetchAsync(IEnumerable<string?> symbols)
    {
        EnsureLoaded();
        MergeFromDisk(); // un altro bot potrebbe averli già scaricati
        List<string> missing;
        lock (Sync)
            missing = symbols.Where(s => !string.IsNullOrWhiteSpace(s))
                             .Select(s => s!.Trim().ToUpperInvariant())
                             .Distinct()
                             .Where(s => !_cache.ContainsKey(s))
                             .ToList();
        if (missing.Count == 0) return;

        int added = 0;
        try
        {
            using var client = new YahooFinanceClient(new YahooFinanceClientOptions());
            foreach (var chunk in missing.Chunk(ChunkSize))
            {
                foreach (var quote in await client.GetQuotesAsync(chunk))
                {
                    var name = (string.IsNullOrWhiteSpace(quote.LongName) ? quote.ShortName : quote.LongName)?.Trim();
                    if (string.IsNullOrEmpty(quote.Symbol) || string.IsNullOrEmpty(name)) continue;
                    lock (Sync) _cache[quote.Symbol] = name.Length > MaxLength ? name[..MaxLength] : name;
                    added++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️  Nomi dei titoli da Yahoo: {ex.GetBaseException().Message}");
        }

        if (added > 0)
        {
            SaveToDisk();
            Console.WriteLine($"🏷️  Nomi dei titoli: {added} simboli aggiornati in cache");
        }
    }

    private static void EnsureLoaded()
    {
        lock (Sync)
        {
            if (_loaded) return;
            _loaded = true;
        }
        MergeFromDisk();
    }

    private static Dictionary<string, string> ReadFile()
    {
        try
        {
            if (File.Exists(CacheFile))
                return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(CacheFile)) ?? new();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️  Cache nomi {CacheFile}: {ex.Message}");
        }
        return new();
    }

    private static void MergeFromDisk()
    {
        using var mutex = new Mutex(false, "BotNomiCache");
        if (!Wait(mutex)) return;
        try
        {
            var fromDisk = ReadFile();
            lock (Sync)
                foreach (var (symbol, name) in fromDisk)
                    _cache.TryAdd(symbol, name);
        }
        finally { mutex.ReleaseMutex(); }
    }

    private static void SaveToDisk()
    {
        using var mutex = new Mutex(false, "BotNomiCache");
        if (!Wait(mutex)) return;
        try
        {
            var merged = ReadFile();
            lock (Sync)
            {
                foreach (var (symbol, name) in _cache)
                    merged[symbol] = name;
                _cache = new Dictionary<string, string>(merged, StringComparer.OrdinalIgnoreCase);
            }

            Directory.CreateDirectory(Path.GetDirectoryName(CacheFile)!);
            var tmp = CacheFile + ".tmp";
            File.WriteAllText(tmp, JsonConvert.SerializeObject(new SortedDictionary<string, string>(merged), Formatting.Indented));
            File.Move(tmp, CacheFile, overwrite: true);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️  Cache nomi {CacheFile}: {ex.Message}");
        }
        finally { mutex.ReleaseMutex(); }
    }

    private static bool Wait(Mutex mutex)
    {
        try { return mutex.WaitOne(TimeSpan.FromSeconds(10)); }
        catch (AbandonedMutexException) { return true; }
    }
}
