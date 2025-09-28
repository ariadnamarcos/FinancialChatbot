using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office.SpreadSheetML.Y2023.MsForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace FinancialChatBot.Servicios
{
    public static class FinancialForecastsGenerator
    {
        public static List<string> questions = new List<string>()
        {
            "¿Cuál es el ticket medio de la empresa?",
            "¿Cuántos empleados tiene actualmente?",
            "¿Qué crecimiento anual en clientes o ventas estimas (%)?",
            "¿Qué costes fijos anuales aproximados tienes?",
            "¿Qué porcentaje de costes variables sobre ventas tienes?"
        };
        public static int CurrentQuestionIndex = 0;
        public static ForecastInputs Inputs = new ForecastInputs();
        private static readonly double[] aprovisionamientosPct = { 0.67, 0.65, 0.60, 0.55 };
        private static readonly double[] personalPct = { 0.25, 0.22, 0.20, 0.18 };
        private static readonly double[] otrosPct = { 0.12, 0.10, 0.09, 0.08 };

        public static string GetNextQuestion()
        {
            string question = questions[CurrentQuestionIndex];
            CurrentQuestionIndex++;
            return question;
        }
        public static bool isThereNextQuestion()
        {
            return CurrentQuestionIndex < questions.Count;
        }

        public static List<(int Year, double Revenue, double Aprovisionamientos, double Personal, double Otros, double EBITDA, double NetIncome, double Cash)>
        GenerateForecast(ForecastInputs inputs)
        {
            var results = new List<(int, double, double, double, double, double, double, double)>();

            double baseRevenue = inputs.AvgTicket * inputs.NumEmployees * 12;
            double previousCash = 0;
            int currentYear = DateTime.Now.Year + 1;

            for (int i = 0; i < inputs.ProjectionYears; i++)
            {
                // crecen ingresos
                double revenue = baseRevenue * Math.Pow(1 + inputs.GrowthRate, i);

                // costes relativos decrecientes (capados al último valor de array si la proyección es más larga)
                double aprovisionamientos = revenue * aprovisionamientosPct[Math.Min(i, aprovisionamientosPct.Length - 1)];
                double personal = revenue * personalPct[Math.Min(i, personalPct.Length - 1)];
                double otros = revenue * otrosPct[Math.Min(i, otrosPct.Length - 1)];

                double ebitda = revenue - (aprovisionamientos + personal + otros);
                double netIncome = ebitda * 0.8; // suponemos impuestos 20%
                double cash = previousCash + netIncome;

                results.Add((currentYear + i, revenue, aprovisionamientos, personal, otros, ebitda, netIncome, cash));
                previousCash = cash;
            }

            return results;
        }
        public static void StoreAnswer(string answer)
        {
            switch (CurrentQuestionIndex - 1)
            {
                case 0:
                    if (!int.TryParse(answer, out int avgTicket))
                        throw new ArgumentException("El ticket medio debe ser un número válido.");
                    Inputs.AvgTicket = avgTicket;
                    break;
                case 1:
                    if (!int.TryParse(answer, out int numEmployees))
                        throw new ArgumentException("El número de empleados debe ser un número válido.");
                    Inputs.NumEmployees = numEmployees;
                    break;
                case 2:
                    if (!double.TryParse(answer, out double growthRate))
                        throw new ArgumentException("El crecimiento anual debe ser un número válido (porcentaje).");
                    Inputs.GrowthRate = growthRate / 100.0;
                    break;
                case 3:
                    if (!double.TryParse(answer, out double fixedCosts))
                        throw new ArgumentException("Los costes fijos deben ser un número válido.");
                    Inputs.FixedCosts = fixedCosts;
                    break;
                case 4:
                    if (!double.TryParse(answer, out double variableCostPct))
                        throw new ArgumentException("El porcentaje de costes variables debe ser un número válido.");
                    Inputs.VariableCostPct = variableCostPct / 100.0;
                    break;
            }
        }
        public static void Reset()
        {
            CurrentQuestionIndex = 0;
            Inputs = new ForecastInputs();
        }
    }
    public class ForecastInputs
    {
        public int AvgTicket { get; set; }
        public int NumEmployees { get; set; }
        public double GrowthRate { get; set; } // %
        public double FixedCosts { get; set; }
        public double VariableCostPct { get; set; }
        public int ProjectionYears { get; set; } = 3;
    }
}
