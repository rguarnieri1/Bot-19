namespace BotCripto.Models;

// Operazione chiusa, con gli stessi dati del blocco "OPERAZIONE CHIUSA" che veniva scritto in
// Logs/Operazioni_chiuse.log. Salvata nella tabella bot19.bot19_operazioni_chiuse.
public class ClosedTradeRecord
{
    public long Id { get; set; }
    public string TradeId { get; set; } = "";   // bot19.bot19_trades.Id
    public string? Symbol { get; set; }
    public string? Isin { get; set; }          // codice ISIN (EODHD)
    public string? NomeTitolo { get; set; }    // nome del titolo (Yahoo Finance)
    public string? Strategy { get; set; }
    public bool IsLong { get; set; }
    public decimal? StopLoss { get; set; }
    public decimal? TargetPrice { get; set; }
    public string? ExitReason { get; set; }
    public decimal EntryPrice { get; set; }
    public decimal? ExitPrice { get; set; }
    public decimal? Profit { get; set; }
    public decimal? ProfitPercentage { get; set; }
    public string? Status { get; set; }
    public DateTime OpenTime { get; set; }
    public DateTime CloseTime { get; set; }

    public static ClosedTradeRecord FromTrade(Trade t) => new()
    {
        TradeId = t.Id,
        Symbol = t.Symbol,
        Isin = t.Isin,
        NomeTitolo = t.NomeTitolo,
        Strategy = t.Strategy,
        IsLong = t.IsLong,
        StopLoss = t.StopLoss,
        TargetPrice = t.TargetPrice,
        ExitReason = t.ExitReason,
        EntryPrice = t.EntryPrice,
        ExitPrice = t.ExitPrice,
        Profit = t.Profit,
        ProfitPercentage = t.ProfitPercentage,
        Status = t.Status,
        OpenTime = t.OpenTime,
        CloseTime = t.CloseTime ?? DateTime.UtcNow
    };
}
