using Newtonsoft.Json;

namespace BotCripto.Models;

public class Candle
{
    public DateTime Time { get; set; }
    public decimal Open { get; set; }
    public decimal High { get; set; }
    public decimal Low { get; set; }
    public decimal Close { get; set; }
    public decimal Volume { get; set; }
}

// Motivo tipizzato di scarto di un segnale (strategia o risk manager): evita di parsare i testi di Signal/Reason.
public enum RejectionReason
{
    None,
    InsufficientData,
    TrendNotAligned,
    NoVolumeData,
    VolumeInsufficient,
    CandleNotStrong,
    PriceVsEma10,
    RsiExtreme,
    NoBreakout,
    AgainstMarketRegime,
    MaxConcurrentTrades,
    ProfitBelowCommissions,
    RiskRewardTooLow,
    StopLossError
}

public class AnalysisResult
{
    public RejectionReason Rejection { get; set; }
    public string Symbol { get; set; }
    public string StrategyName { get; set; }
    public bool IsSignal { get; set; }
    public string Signal { get; set; }
    public decimal CurrentPrice { get; set; }
    public DateTime AnalysisTime { get; set; }
    public Dictionary<string, decimal> Indicators { get; set; } = new();
}

public class Trade
{
    [JsonProperty("Id")]
    public string Id { get; set; }

    [JsonProperty("Symbol")]
    public string Symbol { get; set; }

    // Codice ISIN dell'azione (EODHD, vedi IsinService); null se non disponibile
    [JsonProperty("Isin")]
    public string? Isin { get; set; }
    
    // Nome del titolo (Yahoo Finance, vedi NomeTitoloService); null se non disponibile
    [JsonProperty("NomeTitolo")]
    public string? NomeTitolo { get; set; }

    [JsonProperty("OpenTime")]
    public DateTime OpenTime { get; set; }

    [JsonProperty("CloseTime")]
    public DateTime? CloseTime { get; set; }

    [JsonProperty("EntryPrice")]
    public decimal EntryPrice { get; set; }

    [JsonProperty("ExitPrice")]
    public decimal? ExitPrice { get; set; }

    [JsonProperty("Strategy")]
    public string Strategy { get; set; }

    [JsonProperty("Status")]
    public string Status { get; set; }

    [JsonProperty("Profit")]
    public decimal? Profit { get; set; }

    [JsonProperty("ProfitPercentage")]
    public decimal? ProfitPercentage { get; set; }

    // Dati del paper trading: direzione, livelli di uscita e dimensione (unità dell'asset).
    // I trade registrati prima dell'introduzione del paper trading hanno PositionSize = 0 e non vengono gestiti.
    [JsonProperty("IsLong")]
    public bool IsLong { get; set; } = true;

    [JsonProperty("StopLoss")]
    public decimal StopLoss { get; set; }

    [JsonProperty("TargetPrice")]
    public decimal TargetPrice { get; set; }

    [JsonProperty("PositionSize")]
    public decimal PositionSize { get; set; }

    // Inizio della candela chiusa che ha generato il segnale
    [JsonProperty("SignalCandleTime")]
    public DateTime? SignalCandleTime { get; set; }

    [JsonProperty("ExitReason")]
    public string? ExitReason { get; set; }

    [JsonIgnore]
    public bool IsPaperManaged => PositionSize > 0;

    public Trade()
    {
        Id = Guid.NewGuid().ToString();
        Status = "Open";
    }
}
