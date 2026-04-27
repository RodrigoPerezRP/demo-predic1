namespace WebApplication2.Models;

/// <summary>
/// Mapeo POCO de la tabla Contadores_OnLine de BD_TECNOLOGIAS.
/// Solo incluye las columnas relevantes para la evaluación de patrones.
/// </summary>
public class ContadorOnLine
{
    public long Cod_Cont_OL { get; set; }
    public DateTime Fecha { get; set; }
    public DateTime Hora { get; set; }
    public string CodMaq { get; set; } = string.Empty;
    public string CodMaqMin { get; set; } = string.Empty;

    // Contadores principales (acumulativos/perpetuos)
    public long CoinIn { get; set; }
    public long CoinOut { get; set; }
    public long HandPay { get; set; }
    public long CurrentCredits { get; set; }
    public long CancelCredits { get; set; }
    public long Jackpot { get; set; }
    public long GamesPlayed { get; set; }

    // Billetero (acumulativo)
    public long Bill { get; set; }
    public int Bill1 { get; set; }
    public int Bill2 { get; set; }
    public int Bill5 { get; set; }
    public int Bill10 { get; set; }
    public int Bill20 { get; set; }
    public int Bill50 { get; set; }
    public int Bill100 { get; set; }

    // Tickets (acumulativo)
    public long TicketIn { get; set; }
    public long TicketOut { get; set; }

    // Denominación / Token (convierte créditos a moneda)
    public decimal Token { get; set; }

    // Evento de sistema (253 = Reset)
    public int codevento { get; set; }

    // Empresa y Sala
    public string? Empresa { get; set; }
    public string? Sala { get; set; }
}
