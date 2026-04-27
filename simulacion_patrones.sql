-- =============================================
-- SIMULACIÓN DE PATRONES DE JUEGO
-- Ejecutar paso a paso (cada bloque por separado)
-- para que el MonitoringWorker detecte los cambios
-- =============================================
-- Basado en datos reales de máquina 00139058 (Token=0.01)
-- Usando máquinas ficticias 99990001, 99990002, 99990003

-- =============================================
-- ESCENARIO 1: ROBO DE STACKER
-- Patrón: Inserción masiva de billetes SIN jugar
-- Máquina: 99990001
-- =============================================

-- Paso 1: Lectura base (estado inicial de la máquina)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990001','99990001','699990001', 100000, 80000, 0, 5000, 0, 0, 0, 0, 0, 50000, 0, 0, 0, 5000000, 0,0,0,100,200,300,0, '00000', 1000000, 2000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'AAAA', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 2: Alguien mete billetes ($20 = 2000 créditos), NO juega (CoinIn igual)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990001','99990001','699990001', 100000, 80000, 0, 7000, 0, 0, 0, 0, 0, 50000, 0, 0, 0, 5002000, 0,0,0,100,201,300,0, '00000', 1000000, 2000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'BBBB', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 3: Más billetes ($50 = 5000 créditos), sigue sin jugar
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990001','99990001','699990001', 100000, 80000, 0, 12000, 0, 0, 0, 0, 0, 50000, 0, 0, 0, 5007000, 0,0,0,100,201,301,0, '00000', 1000000, 2000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'CCCC', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 4: Aún más billetes ($100 = 10000), apuesta mínima de 10 créditos (0.10)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990001','99990001','699990001', 100010, 80000, 0, 22000, 0, 0, 0, 0, 0, 50001, 0, 0, 0, 5017000, 0,0,0,100,201,301,1, '00000', 1000000, 2000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'DDDD', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 5: Sigue metiendo billetes masivamente ($200 más), casi no juega
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990001','99990001','699990001', 100020, 80000, 0, 42000, 0, 0, 0, 0, 0, 50002, 0, 0, 0, 5037000, 0,0,0,100,201,301,3, '00000', 1000000, 2000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'EEEE', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 6: Acumula más de $1000 en billetes → ALERTA CONFIRMADA (95%)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990001','99990001','699990001', 100030, 80000, 0, 92000, 0, 0, 0, 0, 0, 50003, 0, 0, 0, 5087000, 0,0,0,100,201,301,8, '00000', 1000000, 2000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'FFFF', 93.1, '01')


-- =============================================
-- ESCENARIO 2: APUESTA EXPONENCIAL
-- Patrón: Apuesta baja → salto grande → premio → baja apuesta
-- Máquina: 99990002
-- =============================================

-- Paso 1: Lectura base
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990002','99990002','699990002', 200000, 180000, 0, 5000, 0, 0, 0, 0, 0, 60000, 0, 0, 0, 8000000, 0,0,0,200,300,400,0, '00000', 2000000, 3000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'A001', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 2: Apuesta base normal (75 créditos = $0.75)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990002','99990002','699990002', 200075, 180010, 0, 4990, 0, 0, 0, 0, 0, 60001, 0, 0, 0, 8000000, 0,0,0,200,300,400,0, '00000', 2000000, 3000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'A002', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 3: Salto exponencial! Apuesta sube a 300 créditos ($3.00)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990002','99990002','699990002', 200375, 180020, 0, 4680, 0, 0, 0, 0, 0, 60002, 0, 0, 0, 8000000, 0,0,0,200,300,400,0, '00000', 2000000, 3000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'A003', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 4: Premio grande! CoinOut sube 600000 créditos ($6000)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990002','99990002','699990002', 200675, 780020, 0, 4380, 0, 0, 0, 0, 0, 60003, 0, 0, 0, 8000000, 0,0,0,200,300,400,0, '00000', 2000000, 3000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'A004', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 5: Decremento abrupto! Apuesta baja a 50 créditos ($0.50) → CONFIRMADO
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990002','99990002','699990002', 200725, 780030, 0, 4340, 0, 0, 0, 0, 0, 60004, 0, 0, 0, 8000000, 0,0,0,200,300,400,0, '00000', 2000000, 3000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'A005', 93.1, '01')


-- =============================================
-- ESCENARIO 3: FRAUDE POST-RESET
-- Patrón: Reset(253) → Billetes → Apuesta → Salto → Premio → Baja
-- Máquina: 99990003
-- =============================================

-- Paso 1: Lectura base
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990003','99990003','699990003', 300000, 280000, 0, 3000, 0, 0, 0, 0, 0, 70000, 0, 0, 0, 9000000, 0,0,0,300,400,500,0, '00000', 3000000, 4000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'B001', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 2: RESET de máquina (codevento = 253)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990003','99990003','699990003', 300000, 280000, 0, 3000, 0, 0, 0, 0, 0, 70000, 0, 0, 0, 9000000, 0,0,0,300,400,500,0, '00000', 3000000, 4000000, 0, 0, 0, 0, 'P', 253, 0, 0, 0, 0, 0, 0.01, 0.01, 'B002', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 3: Post-reset inserción de billetes ($20 = 2000 créditos)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990003','99990003','699990003', 300000, 280000, 0, 5000, 0, 0, 0, 0, 0, 70000, 0, 0, 0, 9002000, 0,0,0,300,401,500,0, '00000', 3000000, 4000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'B003', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 4: Apuesta base (75 créditos = $0.75)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990003','99990003','699990003', 300075, 280010, 0, 4990, 0, 0, 0, 0, 0, 70001, 0, 0, 0, 9002000, 0,0,0,300,401,500,0, '00000', 3000000, 4000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'B004', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 5: Salto exponencial (300 créditos = $3.00)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990003','99990003','699990003', 300375, 280020, 0, 4680, 0, 0, 0, 0, 0, 70002, 0, 0, 0, 9002000, 0,0,0,300,401,500,0, '00000', 3000000, 4000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'B005', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 6: Premio grande ($6000 = 600000 créditos en CoinOut)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990003','99990003','699990003', 300675, 880020, 0, 4380, 0, 0, 0, 0, 0, 70003, 0, 0, 0, 9002000, 0,0,0,300,401,500,0, '00000', 3000000, 4000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'B006', 93.1, '01')

WAITFOR DELAY '00:00:07'

-- Paso 7: Decremento (50 créditos = $0.50) → FRAUDE POST-RESET CONFIRMADO (98%)
INSERT INTO Contadores_OnLine (Fecha, Hora, CodMaq, CodMaqMin, CodTarjeta, CoinIn, CoinOut, HandPay, CurrentCredits, Monto, EftIn, EftOut, CancelCredits, Jackpot, GamesPlayed, TrueIn, TrueOut, TotalDrop, Bill, Bill1, Bill2, Bill5, Bill10, Bill20, Bill50, Bill100, NroTiket, TicketIn, TicketOut, TicketBonusIn, TicketBonusOut, MontoTiket, Progresivo, Enviado, codevento, codcli, codsuper, CodPer, CodAtencion, CodCuadre, PreCredito, Token, crc, PorD, Tficha)
VALUES (GETDATE(), GETDATE(), '99990003','99990003','699990003', 300725, 880030, 0, 4340, 0, 0, 0, 0, 0, 70004, 0, 0, 0, 9002000, 0,0,0,300,401,500,0, '00000', 3000000, 4000000, 0, 0, 0, 0, 'P', 0, 0, 0, 0, 0, 0, 0.01, 0.01, 'B007', 93.1, '01')


-- =============================================
-- LIMPIEZA (ejecutar al final para borrar datos de prueba)
-- =============================================
-- DELETE FROM Contadores_OnLine WHERE CodMaq IN ('99990001','99990002','99990003')
