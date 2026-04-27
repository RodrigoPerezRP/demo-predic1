namespace WebApplication2.Models;

/// <summary>
/// Resultado de la evaluación de un patrón para una máquina.
/// </summary>
public class AlertResult
{
    public string CodMaquina { get; set; } = string.Empty;
    public int Escenario { get; set; }
    public int Probability { get; set; }
    public string Classification { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public ConsoleColor Color { get; set; }
    public string Icon { get; set; } = string.Empty;

    /// <summary>
    /// Clasifica la probabilidad en los 4 niveles definidos y asigna color/icono.
    /// </summary>
    public static AlertResult Create(string codMaquina, int escenario, int probability, string message)
    {
        var result = new AlertResult
        {
            CodMaquina = codMaquina,
            Escenario = escenario,
            Probability = Math.Clamp(probability, 0, 100),
            Message = message
        };

        if (result.Probability < 35)
        {
            result.Classification = "NORMAL";
            result.Color = ConsoleColor.Gray;
            result.Icon = "⚪";
        }
        else if (result.Probability < 50)
        {
            result.Classification = "RARO";
            result.Color = ConsoleColor.Cyan;
            result.Icon = "🔵";
        }
        else if (result.Probability < 70)
        {
            result.Classification = "POSIBLE FRAUDE";
            result.Color = ConsoleColor.DarkYellow;
            result.Icon = "🟠";
        }
        else
        {
            result.Classification = "FRAUDE ALERTA";
            result.Color = ConsoleColor.Red;
            result.Icon = "🔴";
        }

        return result;
    }
}
