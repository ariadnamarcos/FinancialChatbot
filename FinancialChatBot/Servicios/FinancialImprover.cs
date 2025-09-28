using FinancialChatBot.Utils;
using System;
using System.Text;

namespace FinancialChatBot.Servicios
{
    public static class FinancialImprover
    {
        public static string GetImprovementSuggestions(Ratios ratios)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("🔍 Análisis de mejora financiera:");

            // Tasa Anual de Crecimiento Compuesto (5 años)
            if (ratios.TACC_5_ANOS < 0.05m) // <5% es débil
                sb.AppendLine("- Crecimiento bajo en los últimos 5 años: explora nuevos canales de venta o diversificación de productos.");

            // Margen EBITDA
            if (ratios.Margen_EBITDA < 0.1m) // <10% margen bajo
                sb.AppendLine("- Margen EBITDA reducido: revisa estructura de costes y busca eficiencias operativas.");

            // Margen Neto
            if (ratios.Margen_Neto < 0.05m) // <5% es ajustado
                sb.AppendLine("- Margen neto bajo: analiza carga fiscal y financiera para optimizar resultados netos.");

            // Rotación de Activos
            if (ratios.Rotacion_de_activos < 1)
                sb.AppendLine("- Rotación de activos baja: los activos no generan suficientes ventas, considera desinversiones o mejorar productividad.");

            // Periodo de pago vs cobro
            if (ratios.Periodo_pago_vs_cobro > 1) // si es mayor a 1, paga más rápido de lo que cobra
                sb.AppendLine("- Desfase en pagos vs cobros: renegocia plazos con proveedores o mejora gestión de cobros.");

            // ROA (Rentabilidad sobre activos)
            if (ratios.ROA < 0.05m)
                sb.AppendLine("- Rentabilidad sobre activos baja: revisa eficiencia en el uso de activos y busca optimizar inversiones.");

            // Rotación de Existencias
            if (ratios.Rotacion_de_existencias < 1)
                sb.AppendLine("- Rotación de inventarios baja: revisa gestión de stock para evitar capital inmovilizado.");

            // Liquidez
            if (ratios.Liquidez < 1.2m) // <1.2 significa problemas de liquidez
                sb.AppendLine("- Liquidez insuficiente: incrementa caja reduciendo gastos o acelerando cobros.");

            // Endeudamiento
            if (ratios.Endeudamiento > 0.6m) // >60% deuda sobre activos
                sb.AppendLine("- Endeudamiento alto: refuerza el capital propio o reduce deuda bancaria.");

            // Cobertura deuda financiera
            if (ratios.Cobertura_deuda_financiera < 1.5m)
                sb.AppendLine("- Cobertura de deuda financiera débil: renegocia plazos o busca amortizar deuda.");

            // Cobertura gasto financiero
            if (ratios.Cobertura_gasto_financiero < 2)
                sb.AppendLine("- Cobertura de gastos financieros baja: intenta reducir deuda o aumentar EBITDA.");

            // Solvencia
            if (ratios.Solvencia < 1.5m)
                sb.AppendLine("- Solvencia débil: refuerza capital social o aumenta reservas para fortalecer balance.");

            // ✅ Caso en el que no hay problemas
            if (sb.ToString().Trim() == "🔍 Análisis de mejora financiera:")
                sb.AppendLine("✅ Los ratios están dentro de parámetros saludables. Mantén la estrategia actual y prepara un plan de crecimiento.");

            return sb.ToString();
        }
    }
}
