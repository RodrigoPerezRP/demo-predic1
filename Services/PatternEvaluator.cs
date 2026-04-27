using WebApplication2.Models;

namespace WebApplication2.Services;

/// <summary>
/// Motor de evaluación de patrones de juego.
/// Replica la lógica del trigger SQL tg_EvaluaEscenario pero en C#,
/// calculando probabilidades progresivas en lugar de alertas binarias.
/// </summary>
public class PatternEvaluator
{
    /// <summary>
    /// Evalúa los 3 escenarios para una máquina dada su estado y la nueva lectura.
    /// Retorna una lista de alertas (puede haber 0, 1, 2 o 3 alertas simultáneas).
    /// </summary>
    public List<AlertResult> Evaluate(MachineState state, ContadorOnLine current, PatronConfig config)
    {
        var alerts = new List<AlertResult>();

        // Si no hay lectura previa, solo almacenamos y salimos
        if (!state.HasPreviousReading)
            return alerts;

        // Calcular deltas entre lectura actual y la anterior
        var token = current.Token > 0 ? current.Token : state.Token;
        if (token <= 0) return alerts; // Sin token no podemos evaluar

        long diffCoinIn = current.CoinIn - state.PrevCoinIn;
        long diffCoinOut = current.CoinOut - state.PrevCoinOut;
        long diffJackpot = current.Jackpot - state.PrevJackpot;
        long diffCurrentCredits = current.CurrentCredits - state.PrevCurrentCredits;
        long diffBill = current.Bill - state.PrevBill;
        long diffTicketIn = current.TicketIn - state.PrevTicketIn;
        long diffGamesPlayed = current.GamesPlayed - state.PrevGamesPlayed;

        decimal apuestaActual = diffCoinIn * token;
        decimal billMoneda = diffBill * token;
        decimal pagoMaquina = (diffCoinOut + diffCurrentCredits + diffJackpot) * token;

        // Evaluar cada escenario
        var e1 = EvaluateEscenario1(state, diffCoinIn, diffBill, apuestaActual, billMoneda, token, config.Escenario1);
        if (e1 != null) alerts.Add(e1);

        var e2 = EvaluateEscenario2(state, diffCoinIn, apuestaActual, pagoMaquina, token, config.Escenario2);
        if (e2 != null) alerts.Add(e2);

        var e3 = EvaluateEscenario3(state, current, diffCoinIn, diffBill, diffTicketIn, apuestaActual, pagoMaquina, token, config.Escenario3);
        if (e3 != null) alerts.Add(e3);

        return alerts;
    }

    // ==================================================================================
    // ESCENARIO 1: Robo de Stacker
    // Lógica: Inserción reiterada de billetes + apuesta mínima o nula
    // ==================================================================================
    private AlertResult? EvaluateEscenario1(
        MachineState state, long diffCoinIn, long diffBill,
        decimal apuestaActual, decimal billMoneda, decimal token,
        Escenario1Config config)
    {
        // --- CANCELACIÓN: Si el jugador apuesta por encima de la mínima, cancela ---
        if (apuestaActual > config.ApuestaMinima && diffCoinIn > 0)
        {
            if (state.E1_Active)
            {
                state.ResetEscenario1();
            }
            return null;
        }

        // --- TIMEOUT: Si ha pasado el tiempo de evaluación, resetear ---
        if (state.E1_Active && DateTime.Now - state.E1_StartTime > TimeSpan.FromMinutes(config.TiempoEvaluacionMinutos))
        {
            state.ResetEscenario1();
        }

        // --- ACTIVACIÓN: Billetero se mueve y supera el piso ---
        if (billMoneda >= config.PisoBilletero)
        {
            if (!state.E1_Active)
            {
                state.E1_Active = true;
                state.E1_StartTime = DateTime.Now;
                state.E1_AcumuladoBill = 0;
                state.E1_CondicionBilletero = true;
            }

            // Acumular billetes
            state.E1_AcumuladoBill += billMoneda;
        }
        else if (state.E1_Active && diffBill > 0)
        {
            // Billetes insertados pero menos que el piso - seguimos acumulando
            state.E1_AcumuladoBill += billMoneda;
        }

        // Si no está activo, no evaluamos más
        if (!state.E1_Active)
            return null;

        // --- CÁLCULO DE PROBABILIDAD ---
        int probability;
        string message;

        if (state.E1_AcumuladoBill >= config.ValorExponencial)
        {
            // Umbral superado - confirmado
            state.E1_CondicionApuestaMinima = true;
            state.E1_CondicionIncremento = true;
            state.E1_Validated = true;
            probability = 95;
            message = $"Billetero acumulado: {state.E1_AcumuladoBill:F2} >= umbral {config.ValorExponencial:F2}. Apuesta actual: {apuestaActual:F2}. ALERTA CONFIRMADA";
        }
        else
        {
            // Progresión proporcional al acumulado vs umbral
            decimal ratio = state.E1_AcumuladoBill / config.ValorExponencial;
            probability = (int)(ratio * 80) + 10; // Rango 10-90%
            probability = Math.Clamp(probability, 10, 89);
            message = $"Billetero acumulado: {state.E1_AcumuladoBill:F2} / {config.ValorExponencial:F2} ({ratio:P0}). Apuesta actual: {apuestaActual:F2}";
        }

        return AlertResult.Create(state.CodMaquina, 1, probability, message);
    }

    // ==================================================================================
    // ESCENARIO 2: Apuesta Exponencial (Caza de Jackpot)
    // Máquina de estados: ApuestaBase → Incremento → Pagado → Decremento(Confirmado)
    // ==================================================================================
    private AlertResult? EvaluateEscenario2(
        MachineState state, long diffCoinIn,
        decimal apuestaActual, decimal pagoMaquina, decimal token,
        Escenario2Config config)
    {
        // --- TIMEOUT: Resetear si pasa el tiempo ---
        if (state.E2_Phase != EscenarioPhase.Idle &&
            DateTime.Now - state.E2_StartTime > TimeSpan.FromMinutes(config.TiempoEvaluacionMinutos))
        {
            state.ResetEscenario2();
        }

        // --- Si ya fue confirmado/validado, esperar reset natural o timeout ---
        if (state.E2_Validated)
            return null;

        int probability = 0;
        string message = "";

        switch (state.E2_Phase)
        {
            // IDLE → Detectar apuesta base
            case EscenarioPhase.Idle:
                if (apuestaActual >= config.ApuestaMinima && diffCoinIn > 0)
                {
                    state.E2_Phase = EscenarioPhase.ApuestaBase;
                    state.E2_StartTime = DateTime.Now;
                    state.E2_BaseDiffCoinIn = diffCoinIn;
                    state.E2_CondicionApuestaMinima = true;

                    probability = 15;
                    message = $"Apuesta base detectada: {apuestaActual:F2}. Monitoreando incrementos...";
                }
                break;

            // APUESTA BASE → Buscar salto exponencial
            case EscenarioPhase.ApuestaBase:
                if (diffCoinIn <= 0) break;

                // Cancelación: si la apuesta baja por debajo de la base
                if (apuestaActual < state.E2_BaseDiffCoinIn * token)
                {
                    state.ResetEscenario2();
                    return null;
                }

                decimal incremento = apuestaActual - (state.E2_BaseDiffCoinIn * token);

                // ¿Salto exponencial + pago simultáneo?
                if (incremento >= config.ValorExponencial && pagoMaquina >= config.Pago)
                {
                    state.E2_Phase = EscenarioPhase.Pagado;
                    state.E2_PeakDiffCoinIn = diffCoinIn;
                    state.E2_CondicionIncremento = true;
                    state.E2_CondicionPagado = true;

                    probability = 70;
                    message = $"Salto exponencial ({incremento:F2}) + Premio alto ({pagoMaquina:F2}). Verificando decremento...";
                }
                // ¿Solo salto exponencial sin pago?
                else if (incremento >= config.ValorExponencial)
                {
                    state.E2_Phase = EscenarioPhase.Incremento;
                    state.E2_PeakDiffCoinIn = diffCoinIn;
                    state.E2_CondicionIncremento = true;

                    probability = 45;
                    message = $"Salto exponencial detectado: {incremento:F2}. Apuesta: {apuestaActual:F2} vs base {state.E2_BaseDiffCoinIn * token:F2}. Esperando premio...";
                }
                else
                {
                    // Apuesta normal, seguir monitoreando
                    probability = 20;
                    message = $"Apuesta estable: {apuestaActual:F2}. Incremento actual: {incremento:F2} / {config.ValorExponencial:F2}";
                }
                break;

            // INCREMENTO → Buscar pago
            case EscenarioPhase.Incremento:
                if (pagoMaquina >= config.Pago)
                {
                    state.E2_Phase = EscenarioPhase.Pagado;
                    state.E2_CondicionPagado = true;
                    // Preservar el pico del CoinIn para el cálculo de decremento
                    if (diffCoinIn > 0)
                        state.E2_PeakDiffCoinIn = Math.Max(state.E2_PeakDiffCoinIn, diffCoinIn);

                    probability = 70;
                    message = $"Premio alto detectado: {pagoMaquina:F2} >= {config.Pago:F2}. Verificando decremento de apuesta...";
                }
                else
                {
                    if (diffCoinIn > 0)
                        state.E2_PeakDiffCoinIn = Math.Max(state.E2_PeakDiffCoinIn, diffCoinIn);

                    probability = 50;
                    message = $"Esperando premio alto. Pago actual: {pagoMaquina:F2} / {config.Pago:F2}";
                }
                break;

            // PAGADO → Buscar decremento (bajada abrupta de apuesta)
            case EscenarioPhase.Pagado:
                if (diffCoinIn > 0)
                {
                    decimal decremento = (state.E2_PeakDiffCoinIn * token) - apuestaActual;
                    if (decremento >= config.Decremento)
                    {
                        state.E2_Phase = EscenarioPhase.Confirmado;
                        state.E2_CondicionDecremento = true;
                        state.E2_Validated = true;

                        probability = 95;
                        message = $"PATRÓN CONFIRMADO. Decremento: {decremento:F2}. Apuesta bajó de {state.E2_PeakDiffCoinIn * token:F2} a {apuestaActual:F2}";
                    }
                    else
                    {
                        probability = 75;
                        message = $"Post-premio. Apuesta actual: {apuestaActual:F2}. Decremento: {decremento:F2} / {config.Decremento:F2}";
                    }
                }
                else
                {
                    probability = 72;
                    message = $"Post-premio. Sin apuesta en esta lectura. Esperando decremento...";
                }
                break;
        }

        if (probability > 0)
            return AlertResult.Create(state.CodMaquina, 2, probability, message);

        return null;
    }

    // ==================================================================================
    // ESCENARIO 3: Fraude Post-Reset
    // Disparador: Evento 253 (Reset) → luego Bill/Ticket → Escenario 2 completo
    // ==================================================================================
    private AlertResult? EvaluateEscenario3(
        MachineState state, ContadorOnLine current,
        long diffCoinIn, long diffBill, long diffTicketIn,
        decimal apuestaActual, decimal pagoMaquina, decimal token,
        Escenario3Config config)
    {
        // --- TIMEOUT ---
        if (state.E3_CondicionEvento &&
            DateTime.Now - state.E3_ResetTime > TimeSpan.FromMinutes(config.TiempoEvaluacionMinutos))
        {
            state.ResetEscenario3();
        }

        // --- Si ya fue confirmado, esperar reset natural ---
        if (state.E3_Validated)
            return null;

        int probability = 0;
        string message = "";

        // --- DISPARADOR: Detectar evento de Reset (253) ---
        if (current.codevento == config.CodigoEventoReset && !state.E3_CondicionEvento)
        {
            state.E3_ResetDetected = true;
            state.E3_ResetTime = DateTime.Now;
            state.E3_Phase = EscenarioPhase.Idle;
            state.E3_CondicionEvento = true;
            state.E3_AcumuladoBill = 0;

            probability = 20;
            message = $"RESET detectado (evento {config.CodigoEventoReset}). Iniciando vigilancia post-reset...";
            return AlertResult.Create(state.CodMaquina, 3, probability, message);
        }

        // Si no hay evento de reset activo, no evaluamos
        if (!state.E3_CondicionEvento)
            return null;

        // --- FASE 1: BilleteroTicketIn post-reset ---
        if (state.E3_CondicionEvento && !state.E3_CondicionBilleteroTicketIn)
        {
            decimal billMoneda = diffBill * token;
            decimal ticketMoneda = diffTicketIn * token;

            if (billMoneda >= config.PisoBilleteroTicketIn || ticketMoneda >= config.PisoBilleteroTicketIn)
            {
                state.E3_CondicionBilleteroTicketIn = true;
                state.E3_AcumuladoBill += billMoneda;

                probability = 35;
                message = $"Post-Reset: Inserción de fondos detectada. Bill: {billMoneda:F2}, Ticket: {ticketMoneda:F2}. Monitoreando patrón de juego...";
            }
            else
            {
                probability = 22;
                message = $"Post-Reset: Esperando inserción de fondos significativa...";
            }

            return AlertResult.Create(state.CodMaquina, 3, probability, message);
        }

        // --- FASE 2: ApuestaMinima post-reset ---
        if (state.E3_CondicionBilleteroTicketIn && !state.E3_CondicionApuestaMinima)
        {
            if (apuestaActual >= config.ApuestaMinima && diffCoinIn > 0)
            {
                state.E3_CondicionApuestaMinima = true;
                state.E3_BaseDiffCoinIn = diffCoinIn;
                state.E3_Phase = EscenarioPhase.ApuestaBase;

                probability = 45;
                message = $"Post-Reset: Apuesta base detectada: {apuestaActual:F2}. Monitoreando salto exponencial...";
            }
            else
            {
                probability = 37;
                message = $"Post-Reset: Fondos insertados, esperando apuesta base...";
            }

            return AlertResult.Create(state.CodMaquina, 3, probability, message);
        }

        // --- FASE 3: Incremento exponencial ---
        if (state.E3_CondicionApuestaMinima && !state.E3_CondicionIncremento)
        {
            if (diffCoinIn > 0)
            {
                // Cancelación: apuesta baja por debajo de la base
                if (apuestaActual < state.E3_BaseDiffCoinIn * token)
                {
                    state.ResetEscenario3();
                    return null;
                }

                decimal incremento = apuestaActual - (state.E3_BaseDiffCoinIn * token);

                if (incremento >= config.ValorExponencial && pagoMaquina >= config.Pago)
                {
                    // Incremento + Pago simultáneo
                    state.E3_CondicionIncremento = true;
                    state.E3_CondicionPagado = true;
                    state.E3_PeakDiffCoinIn = diffCoinIn;
                    state.E3_Phase = EscenarioPhase.Pagado;

                    probability = 80;
                    message = $"Post-Reset: Salto exponencial ({incremento:F2}) + Premio ({pagoMaquina:F2}). Verificando decremento...";
                }
                else if (incremento >= config.ValorExponencial)
                {
                    state.E3_CondicionIncremento = true;
                    state.E3_PeakDiffCoinIn = diffCoinIn;
                    state.E3_Phase = EscenarioPhase.Incremento;

                    probability = 60;
                    message = $"Post-Reset: Salto exponencial detectado: {incremento:F2}. Esperando premio...";
                }
                else
                {
                    probability = 48;
                    message = $"Post-Reset: Apuesta {apuestaActual:F2}. Incremento: {incremento:F2} / {config.ValorExponencial:F2}";
                }
            }
            else
            {
                probability = 45;
                message = $"Post-Reset: Sin apuesta en esta lectura. Monitoreando...";
            }

            return AlertResult.Create(state.CodMaquina, 3, probability, message);
        }

        // --- FASE 4: Esperando pago (si incremento ya fue detectado) ---
        if (state.E3_CondicionIncremento && !state.E3_CondicionPagado)
        {
            if (pagoMaquina >= config.Pago)
            {
                state.E3_CondicionPagado = true;
                state.E3_Phase = EscenarioPhase.Pagado;
                if (diffCoinIn > 0)
                    state.E3_PeakDiffCoinIn = Math.Max(state.E3_PeakDiffCoinIn, diffCoinIn);

                probability = 80;
                message = $"Post-Reset: Premio alto detectado: {pagoMaquina:F2}. Verificando decremento...";
            }
            else
            {
                if (diffCoinIn > 0)
                    state.E3_PeakDiffCoinIn = Math.Max(state.E3_PeakDiffCoinIn, diffCoinIn);

                probability = 62;
                message = $"Post-Reset: Esperando premio. Pago actual: {pagoMaquina:F2} / {config.Pago:F2}";
            }

            return AlertResult.Create(state.CodMaquina, 3, probability, message);
        }

        // --- FASE 5: Esperando decremento (bajada abrupta de apuesta) ---
        if (state.E3_CondicionPagado && !state.E3_CondicionDecremento)
        {
            if (diffCoinIn > 0)
            {
                decimal decremento = (state.E3_PeakDiffCoinIn * token) - apuestaActual;
                if (decremento >= config.Decremento)
                {
                    state.E3_CondicionDecremento = true;
                    state.E3_Validated = true;
                    state.E3_Phase = EscenarioPhase.Confirmado;

                    probability = 98;
                    message = $"Post-Reset: PATRÓN CONFIRMADO. Reset + Salto + Premio + Decremento ({decremento:F2}). FRAUDE ALTAMENTE PROBABLE";
                }
                else
                {
                    probability = 82;
                    message = $"Post-Reset: Post-premio. Decremento: {decremento:F2} / {config.Decremento:F2}";
                }
            }
            else
            {
                probability = 80;
                message = $"Post-Reset: Post-premio. Sin apuesta en esta lectura. Esperando decremento...";
            }

            return AlertResult.Create(state.CodMaquina, 3, probability, message);
        }

        return null;
    }
}
