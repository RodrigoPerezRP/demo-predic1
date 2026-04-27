using System.Collections.Concurrent;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using WebApplication2.Models;

namespace WebApplication2.Services;

/// <summary>
/// BackgroundService que hace polling periódico a la tabla Contadores_OnLine,
/// calcula deltas por máquina, y evalúa los 3 escenarios de fraude en tiempo real.
/// Las alertas se imprimen por consola con colores según el nivel de riesgo.
/// </summary>
public class MonitoringWorker : BackgroundService
{
    private readonly ILogger<MonitoringWorker> _logger;
    private readonly string _connectionString;
    private readonly PatronConfig _config;
    private readonly PatternEvaluator _evaluator;

    private long _lastProcessedId = 0;
    private readonly ConcurrentDictionary<string, MachineState> _machineStates = new();

    public MonitoringWorker(
        ILogger<MonitoringWorker> logger,
        IConfiguration configuration,
        IOptions<PatronConfig> config,
        PatternEvaluator evaluator)
    {
        _logger = logger;
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionString 'DefaultConnection' no encontrada en appsettings.json");
        _config = config.Value;
        _evaluator = evaluator;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {

        PrintBanner();

        await InitializeLastProcessedId(stoppingToken);
        _logger.LogInformation("Último Cod_Cont_OL en BD: {LastId}. Comenzando monitoreo en tiempo real...", _lastProcessedId);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PollAndEvaluate(stoppingToken);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error de conexión a BD_TECNOLOGIAS. Reintentando en {Seconds}s...", _config.PollingIntervalSeconds);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error inesperado en el ciclo de monitoreo");
            }

            await Task.Delay(_config.PollingIntervalSeconds * 1000, stoppingToken);
        }

        _logger.LogInformation("=== MonitoringWorker detenido ===");
    }

    /// <summary>
    /// Inicializa el cursor al máximo ID actual para comenzar desde "ahora".
    /// </summary>
    private async Task InitializeLastProcessedId(CancellationToken ct)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(ct);

            var maxId = await connection.ExecuteScalarAsync<long?>(
                "SELECT MAX(Cod_Cont_OL) FROM Contadores_OnLine WITH (NOLOCK)");

            _lastProcessedId = maxId ?? 0;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo obtener el último ID. Comenzando desde 0.");
            _lastProcessedId = 0;
        }
    }

    /// <summary>
    /// Ciclo principal: consulta registros nuevos, agrupa por máquina, evalúa patrones.
    /// </summary>
    private async Task PollAndEvaluate(CancellationToken ct)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(ct);

        var records = (await connection.QueryAsync<ContadorOnLine>(
            @"SELECT
                Cod_Cont_OL, Fecha, Hora, CodMaq, CoinIn, CoinOut, HandPay,
                CurrentCredits, CancelCredits, Jackpot, GamesPlayed,
                Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100,
                TicketIn, TicketOut, Token, codevento, Empresa, Sala
              FROM Contadores_OnLine WITH (NOLOCK)
              WHERE Cod_Cont_OL > @lastId
              ORDER BY Cod_Cont_OL",
            new { lastId = _lastProcessedId })).ToList();

        if (records.Count == 0)
            return;

        var grouped = records.GroupBy(r => r.CodMaq);
        int totalAlerts = 0;

        foreach (var group in grouped)
        {
            var machineCode = group.Key;
            var state = _machineStates.GetOrAdd(machineCode, code => new MachineState(code));

            foreach (var record in group.OrderBy(r => r.Cod_Cont_OL))
            {
                var alerts = _evaluator.Evaluate(state, record, _config);

                if (state.HasPreviousReading)
                {
                    decimal token = record.Token > 0 ? record.Token : state.Token;
                    long diffCoinIn = record.CoinIn - state.PrevCoinIn;
                    long diffBill = record.Bill - state.PrevBill;
                    long diffCoinOut = record.CoinOut - state.PrevCoinOut;

                    if (diffCoinIn > 0 || diffBill > 0 || diffCoinOut > 0)
                    {
                        var prevColor = Console.ForegroundColor;
                    }
                }

                foreach (var alert in alerts)
                {
                    PrintAlert(alert);
                    totalAlerts++;
                }

                state.UpdatePrevious(record);
            }
        }


        _lastProcessedId = records.Max(r => r.Cod_Cont_OL);

        if (records.Count > 0)
        {
            _logger.LogDebug("Procesados {Count} registros. Último ID: {LastId}. Alertas: {Alerts}. Máquinas activas: {Machines}",
                records.Count, _lastProcessedId, totalAlerts, _machineStates.Count);
        }
    }

    /// <summary>
    /// Imprime una alerta en consola con color según clasificación de riesgo.
    /// </summary>
    private static void PrintAlert(AlertResult alert)
    {
        var prevColor = Console.ForegroundColor;

        Console.ForegroundColor = alert.Color;
        Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {alert.Icon} {alert.Classification} ({alert.Probability}%) - Máquina {alert.CodMaquina} - Escenario {alert.Escenario}: {alert.Message}");
        Console.ForegroundColor = prevColor;
    }

    /// <summary>
    /// Imprime banner informativo al iniciar el worker.
    /// </summary>
    private void PrintBanner()
    {
        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine("╠══════════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  Clasificación de riesgo:                                       ║");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("║  ⚪  0-35%  = NORMAL                                            ║");
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("║  🔵 35-50%  = RARO                                              ║");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("║  🟠 50-70%  = POSIBLE FRAUDE                                    ║");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("║  🔴 70-100% = FRAUDE ALERTA                                     ║");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("╚══════════════════════════════════════════════════════════════════╝");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine();
        Console.WriteLine($"  Polling cada {_config.PollingIntervalSeconds} segundos...");
        Console.WriteLine($"  Escenario 1: ApuestaMin={_config.Escenario1.ApuestaMinima}, Umbral={_config.Escenario1.ValorExponencial}, Tiempo={_config.Escenario1.TiempoEvaluacionMinutos}min");
        Console.WriteLine($"  Escenario 2: ApuestaMin={_config.Escenario2.ApuestaMinima}, ValExp={_config.Escenario2.ValorExponencial}, Pago={_config.Escenario2.Pago}, Dec={_config.Escenario2.Decremento}");
        Console.WriteLine($"  Escenario 3: ResetEvt={_config.Escenario3.CodigoEventoReset}, PisoBill={_config.Escenario3.PisoBilleteroTicketIn}, Pago={_config.Escenario3.Pago}");
        Console.WriteLine();
        Console.ResetColor();
    }
}
