using System;

namespace Seguimiento_Fragaria
{
    /// <summary>
    /// Representa un ciclo completo de análisis de consumo vegetal
    /// corregido por pérdidas de evapo-transpiración (ET).
    ///
    /// PROTOCOLO:
    ///   1. Registrar estado inicial (EC, pH, volumen de referencia V0).
    ///   2. Dejar actuar a las plantas durante el período de observación.
    ///   3. Reponer agua hasta V0 → registrar litros añadidos.
    ///   4. Esperar estabilización de la mezcla.
    ///   5. Medir EC y pH finales normalizados.
    ///   6. Calcular consumo real de nutrientes (ΔEC corregido).
    /// </summary>
    public class CicloAnalisis
    {
        // ── Estado inicial ──────────────────────────────────────────────
        public DateTime FechaInicio       { get; set; }
        public double   EC_Inicial        { get; set; }   // µS/cm o mS/cm
        public double   pH_Inicial        { get; set; }
        public double   VolumenRef_L      { get; set; }   // V0 en litros

        // ── Reposición de agua (corrección ET) ─────────────────────────
        public DateTime FechaReposicion   { get; set; }
        public double   EC_AntesReposicion  { get; set; } // EC concentrada por ET
        public double   pH_AntesReposicion  { get; set; }
        public double   LitrosRepuestos   { get; set; }   // agua pura añadida

        // ── Estado final (tras estabilización post-reposición) ──────────
        public DateTime FechaFinal        { get; set; }
        public double   EC_Final          { get; set; }   // EC normalizada
        public double   pH_Final          { get; set; }

        // ── Resultados calculados ───────────────────────────────────────

        /// <summary>
        /// EC que tendríamos si las plantas solo hubieran consumido agua
        /// (sin consumo de nutrientes). Sirve como línea base de comparación.
        ///   EC_esperada = EC_Inicial × V0 / (V0 + LitrosRepuestos)
        /// Si EC_Final &lt; EC_EsperadaSinConsumoNutrientes → hay consumo real de nutrientes.
        /// </summary>
        public double EC_EsperadaSinConsumoNutrientes =>
            VolumenRef_L > 0
                ? EC_Inicial * VolumenRef_L / (VolumenRef_L + LitrosRepuestos)
                : 0;

        /// <summary>
        /// Variación de EC atribuible exclusivamente a la actividad vegetal
        /// (consumo de nutrientes), ya descontado el efecto de concentración por ET.
        /// Valor negativo = las plantas consumen nutrientes activamente.
        /// </summary>
        public double DeltaEC_Corregida =>
            EC_Final - EC_EsperadaSinConsumoNutrientes;

        /// <summary>
        /// Variación de pH tras la normalización de volumen.
        /// </summary>
        public double DeltapH =>
            pH_Final - pH_Inicial;

        /// <summary>
        /// Porcentaje del volumen original perdido por evapo-transpiración
        /// durante el período de observación.
        /// </summary>
        public double PorcentajeET =>
            VolumenRef_L > 0
                ? (LitrosRepuestos / VolumenRef_L) * 100.0
                : 0;

        /// <summary>
        /// Diagnóstico textual del ciclo basado en los resultados calculados.
        /// </summary>
        public string Diagnostico
        {
            get
            {
                if (LitrosRepuestos <= 0 || EC_Final <= 0)
                    return "Datos incompletos para diagnóstico.";

                string consumoNutrientes = DeltaEC_Corregida switch
                {
                    < -0.2 => "Consumo ALTO de nutrientes por las plantas.",
                    < -0.05 => "Consumo MODERADO de nutrientes por las plantas.",
                    <= 0.05 => "Consumo de nutrientes dentro del margen de error.",
                    _ => "EC final superior a la esperada: posible acumulación de sales."
                };

                string consumoAgua = PorcentajeET switch
                {
                    > 20 => $"ET elevada ({PorcentajeET:0.0}%): revisar humedad/temperatura.",
                    > 10 => $"ET moderada ({PorcentajeET:0.0}%).",
                    _ => $"ET baja ({PorcentajeET:0.0}%)."
                };

                string variacionPH = DeltapH switch
                {
                    < -0.5 => $"pH bajó {Math.Abs(DeltapH):0.00}: posible consumo de aniones (NO₃⁻, SO₄²⁻).",
                    > 0.5 => $"pH subió {DeltapH:0.00}: posible consumo de cationes (NH₄⁺, K⁺).",
                    _ => $"pH estable (Δ={DeltapH:+0.00;-0.00})."
                };

                return $"{consumoNutrientes} | {consumoAgua} | {variacionPH}";
            }
        }
    }

    /// <summary>
    /// Lógica de cálculo y persistencia de ciclos de análisis ET.
    /// Se integra con el DatabaseService existente mediante SQLite.
    /// </summary>
    public static class AnalisisEvapotranspiracion
    {
        /// <summary>
        /// Nombre de la tabla SQLite donde se persisten los ciclos.
        /// </summary>
        public const string NombreTabla = "CiclosAnalisis";

        /// <summary>
        /// DDL para crear la tabla si no existe.
        /// Llamar desde DatabaseService.InicializarBaseDatos().
        /// </summary>
        public static readonly string SqlCrearTabla = $"""
            CREATE TABLE IF NOT EXISTS {NombreTabla} (
                Id                              INTEGER PRIMARY KEY AUTOINCREMENT,
                FechaInicio                     TEXT    NOT NULL,
                EC_Inicial                      REAL    NOT NULL,
                pH_Inicial                      REAL    NOT NULL,
                VolumenRef_L                    REAL    NOT NULL,
                FechaReposicion                 TEXT,
                EC_AntesReposicion              REAL,
                pH_AntesReposicion              REAL,
                LitrosRepuestos                 REAL,
                FechaFinal                      TEXT,
                EC_Final                        REAL,
                pH_Final                        REAL,
                Diagnostico                     TEXT
            );
            """;

        // ── Helpers de cálculo puro (sin dependencia de UI ni BD) ────────

        /// <summary>
        /// Calcula la EC esperada si solo hubiera consumo de agua (sin nutrientes).
        /// </summary>
        public static double CalcularEC_EsperadaSinNutrientes(
            double ecInicial, double volumenRef_L, double litrosRepuestos)
        {
            if (volumenRef_L <= 0) return 0;
            return ecInicial * volumenRef_L / (volumenRef_L + litrosRepuestos);
        }

        /// <summary>
        /// Calcula el ΔEC corregido por ET.
        /// Negativo = consumo de nutrientes. Positivo = acumulación de sales.
        /// </summary>
        public static double CalcularDeltaEC_Corregida(
            double ecInicial, double ecFinal,
            double volumenRef_L, double litrosRepuestos)
        {
            double ecEsperada = CalcularEC_EsperadaSinNutrientes(
                ecInicial, volumenRef_L, litrosRepuestos);
            return ecFinal - ecEsperada;
        }

        /// <summary>
        /// Genera el texto de diagnóstico completo para mostrar en la UI.
        /// </summary>
        public static string GenerarResumen(CicloAnalisis ciclo)
        {
            return
                $"── Ciclo {ciclo.FechaInicio:dd/MM/yyyy HH:mm} → {ciclo.FechaFinal:dd/MM/yyyy HH:mm} ──\n" +
                $"  EC inicial:          {ciclo.EC_Inicial:0.000}\n" +
                $"  EC antes reposición: {ciclo.EC_AntesReposicion:0.000}  (+ET concentración)\n" +
                $"  Litros repuestos:    {ciclo.LitrosRepuestos:0.00} L  ({ciclo.PorcentajeET:0.0}% del volumen)\n" +
                $"  EC esperada (solo agua): {ciclo.EC_EsperadaSinConsumoNutrientes:0.000}\n" +
                $"  EC final medida:     {ciclo.EC_Final:0.000}\n" +
                $"  ΔEC corregido:       {ciclo.DeltaEC_Corregida:+0.000;-0.000}  " +
                    $"({(ciclo.DeltaEC_Corregida < 0 ? "consumo de nutrientes" : "acumulación")})\n" +
                $"  ΔpH:                 {ciclo.DeltapH:+0.00;-0.00}\n" +
                $"  Diagnóstico: {ciclo.Diagnostico}";
        }
    }
}
