namespace WebApplication2.Models;

/// <summary>
/// Estado en memoria de una máquina. Mantiene lecturas previas y el progreso
/// de evaluación para cada escenario de patrón.
/// </summary>
public class MachineState
{
    public string CodMaquina { get; }
    public long LastCod_Cont_OL { get; set; }
    public DateTime LastUpdate { get; set; }
    public decimal Token { get; set; }

    // --- Lecturas previas (para calcular deltas) ---
    public bool HasPreviousReading { get; set; } = false;
    public long PrevCoinIn { get; set; }
    public long PrevCoinOut { get; set; }
    public long PrevJackpot { get; set; }
    public long PrevCurrentCredits { get; set; }
    public long PrevBill { get; set; }
    public long PrevTicketIn { get; set; }
    public long PrevGamesPlayed { get; set; }

    // ============================================
    // ESCENARIO 1: Robo de Stacker
    // ============================================
    public bool E1_Active { get; set; } = false;
    public DateTime E1_StartTime { get; set; }
    public decimal E1_AcumuladoBill { get; set; } = 0;
    public bool E1_CondicionBilletero { get; set; } = false;
    public bool E1_CondicionApuestaMinima { get; set; } = false;
    public bool E1_CondicionIncremento { get; set; } = false;
    public bool E1_Validated { get; set; } = false;

    // ============================================
    // ESCENARIO 2: Apuesta Exponencial
    // ============================================
    public EscenarioPhase E2_Phase { get; set; } = EscenarioPhase.Idle;
    public decimal E2_BaseDiffCoinIn { get; set; } = 0;
    public decimal E2_PeakDiffCoinIn { get; set; } = 0;
    public DateTime E2_StartTime { get; set; }
    public bool E2_CondicionApuestaMinima { get; set; } = false;
    public bool E2_CondicionIncremento { get; set; } = false;
    public bool E2_CondicionPagado { get; set; } = false;
    public bool E2_CondicionDecremento { get; set; } = false;
    public bool E2_Validated { get; set; } = false;

    // ============================================
    // ESCENARIO 3: Post-Reset + Apuesta Exponencial
    // ============================================
    public bool E3_ResetDetected { get; set; } = false;
    public DateTime E3_ResetTime { get; set; }
    public EscenarioPhase E3_Phase { get; set; } = EscenarioPhase.Idle;
    public decimal E3_BaseDiffCoinIn { get; set; } = 0;
    public decimal E3_PeakDiffCoinIn { get; set; } = 0;
    public decimal E3_AcumuladoBill { get; set; } = 0;
    public bool E3_CondicionEvento { get; set; } = false;
    public bool E3_CondicionBilleteroTicketIn { get; set; } = false;
    public bool E3_CondicionApuestaMinima { get; set; } = false;
    public bool E3_CondicionIncremento { get; set; } = false;
    public bool E3_CondicionPagado { get; set; } = false;
    public bool E3_CondicionDecremento { get; set; } = false;
    public bool E3_Validated { get; set; } = false;

    public MachineState(string codMaquina)
    {
        CodMaquina = codMaquina;
    }

    /// <summary>
    /// Actualiza las lecturas previas con los valores del registro actual.
    /// </summary>
    public void UpdatePrevious(ContadorOnLine record)
    {
        HasPreviousReading = true;
        PrevCoinIn = record.CoinIn;
        PrevCoinOut = record.CoinOut;
        PrevJackpot = record.Jackpot;
        PrevCurrentCredits = record.CurrentCredits;
        PrevBill = record.Bill;
        PrevTicketIn = record.TicketIn;
        PrevGamesPlayed = record.GamesPlayed;
        Token = record.Token;
        LastCod_Cont_OL = record.Cod_Cont_OL;
        LastUpdate = record.Hora;
    }

    /// <summary>
    /// Resetea el estado del Escenario 1.
    /// </summary>
    public void ResetEscenario1()
    {
        E1_Active = false;
        E1_AcumuladoBill = 0;
        E1_CondicionBilletero = false;
        E1_CondicionApuestaMinima = false;
        E1_CondicionIncremento = false;
        E1_Validated = false;
    }

    /// <summary>
    /// Resetea el estado del Escenario 2.
    /// </summary>
    public void ResetEscenario2()
    {
        E2_Phase = EscenarioPhase.Idle;
        E2_BaseDiffCoinIn = 0;
        E2_PeakDiffCoinIn = 0;
        E2_CondicionApuestaMinima = false;
        E2_CondicionIncremento = false;
        E2_CondicionPagado = false;
        E2_CondicionDecremento = false;
        E2_Validated = false;
    }

    /// <summary>
    /// Resetea el estado del Escenario 3.
    /// </summary>
    public void ResetEscenario3()
    {
        E3_ResetDetected = false;
        E3_Phase = EscenarioPhase.Idle;
        E3_BaseDiffCoinIn = 0;
        E3_PeakDiffCoinIn = 0;
        E3_AcumuladoBill = 0;
        E3_CondicionEvento = false;
        E3_CondicionBilleteroTicketIn = false;
        E3_CondicionApuestaMinima = false;
        E3_CondicionIncremento = false;
        E3_CondicionPagado = false;
        E3_CondicionDecremento = false;
        E3_Validated = false;
    }
}

/// <summary>
/// Fases de avance en la máquina de estados de los escenarios 2 y 3.
/// </summary>
public enum EscenarioPhase
{
    Idle,
    ApuestaBase,
    Incremento,
    Pagado,
    Confirmado
}
