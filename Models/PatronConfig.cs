namespace WebApplication2.Models;

/// <summary>
/// Configuración tipada que mapea la sección "PatronConfig" de appsettings.json
/// </summary>
public class PatronConfig
{
    public int PollingIntervalSeconds { get; set; } = 5;
    public Escenario1Config Escenario1 { get; set; } = new();
    public Escenario2Config Escenario2 { get; set; } = new();
    public Escenario3Config Escenario3 { get; set; } = new();
}

public class Escenario1Config
{
    /// <summary>
    /// Si el jugador apuesta por encima de esto, se cancela la alerta (conducta normal).
    /// </summary>
    public decimal ApuestaMinima { get; set; } = 0.5m;

    /// <summary>
    /// Umbral de billetes acumulados (en moneda) para confirmar alerta.
    /// </summary>
    public decimal ValorExponencial { get; set; } = 1000m;

    /// <summary>
    /// Ventana de tiempo para evaluar el patrón.
    /// </summary>
    public int TiempoEvaluacionMinutos { get; set; } = 30;

    /// <summary>
    /// Mínimo de billetes insertados (en moneda) para iniciar monitoreo.
    /// </summary>
    public decimal PisoBilletero { get; set; } = 10m;
}

public class Escenario2Config
{
    /// <summary>
    /// Umbral mínimo de apuesta para iniciar seguimiento.
    /// </summary>
    public decimal ApuestaMinima { get; set; } = 0.5m;

    /// <summary>
    /// Diferencia mínima entre apuesta base y apuesta alta para considerar salto exponencial.
    /// </summary>
    public decimal ValorExponencial { get; set; } = 0.30m;

    /// <summary>
    /// Monto mínimo de pago de la máquina (CC + CoinOut + Jackpot) para considerar premio alto.
    /// </summary>
    public decimal Pago { get; set; } = 5000m;

    /// <summary>
    /// Diferencia mínima de caída en apuesta después del premio para confirmar patrón.
    /// </summary>
    public decimal Decremento { get; set; } = 0.30m;

    /// <summary>
    /// Ventana de tiempo para evaluar el patrón.
    /// </summary>
    public int TiempoEvaluacionMinutos { get; set; } = 30;
}

public class Escenario3Config
{
    /// <summary>
    /// Código de evento que indica un Reset de la máquina.
    /// </summary>
    public int CodigoEventoReset { get; set; } = 253;

    public decimal ApuestaMinima { get; set; } = 0.5m;
    public decimal ValorExponencial { get; set; } = 0.30m;
    public decimal Pago { get; set; } = 5000m;
    public decimal Decremento { get; set; } = 0.30m;
    public int TiempoEvaluacionMinutos { get; set; } = 30;

    /// <summary>
    /// Mínimo de billetes/ticket insertados post-reset (en moneda) para activar sospecha.
    /// </summary>
    public decimal PisoBilleteroTicketIn { get; set; } = 10m;
}
