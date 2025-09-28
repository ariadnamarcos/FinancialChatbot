using DocumentFormat.OpenXml.Math;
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
        public static Queue<string> PendingQuestions = new Queue<string>(new[]
        {
            "¿Cuál es el ticket medio de la empresa?",
            "¿Cuántos empleados tiene actualmente?",
            "¿Qué crecimiento anual en clientes o ventas estimas (%)?",
            "¿Qué costes fijos anuales aproximados tienes?",
            "¿Qué porcentaje de costes variables sobre ventas tienes?"
        });
        public static int CurrentQuestionIndex = 0;
        public static ForecastInputs Inputs = new ForecastInputs();

        public static string GetNextQuestion()
        {
            if (PendingQuestions.Count > 0)
                return PendingQuestions.Dequeue();
            return "Gracias, ya tengo la información suficiente para calcular una primera proyección.";
        }
        public static bool isThereNextQuestion() => CurrentQuestionIndex == 0;

        public static List<(int Year, double Revenue, double EBITDA, double NetIncome)>
            GenerateForecast(ForecastInputs inputs)
        {
            var results = new List<(int, double, double, double)>();
            double revenue = inputs.AvgTicket * 12 * inputs.NumEmployees; // Ejemplo base

            for (int i = 1; i <= inputs.ProjectionYears; i++)
            {
                revenue *= (1 + inputs.GrowthRate / 100);
                double variableCosts = revenue * inputs.VariableCostPct / 100;
                double ebitda = revenue - variableCosts - inputs.FixedCosts;
                double netIncome = ebitda * 0.8; // supongamos impuestos/cargas 20%

                results.Add((DateTime.Now.Year + i, revenue, ebitda, netIncome));
            }
            return results;
        }
        public static void StoreAnswer(string answer)
        {
            switch (CurrentQuestionIndex)
            {
                case 0:
                    if (!int.TryParse(answer, out int avgTicket))
                        throw new ArgumentException("El ticket medio debe ser un número entero válido.");
                    Inputs.AvgTicket = avgTicket;
                    break;

                case 1:
                    if (!int.TryParse(answer, out int numEmployees))
                        throw new ArgumentException("El número de empleados debe ser un número entero válido.");
                    Inputs.NumEmployees = numEmployees;
                    break;

                case 2:
                    if (!double.TryParse(answer, out double growthRate))
                        throw new ArgumentException("El crecimiento anual debe ser un número válido (porcentaje).");
                    Inputs.GrowthRate = growthRate;
                    break;

                case 3:
                    if (!double.TryParse(answer, out double fixedCosts))
                        throw new ArgumentException("Los costes fijos deben ser un número válido.");
                    Inputs.FixedCosts = fixedCosts;
                    break;

                case 4:
                    if (!double.TryParse(answer, out double variableCostPct))
                        throw new ArgumentException("El porcentaje de costes variables debe ser un número válido.");
                    Inputs.VariableCostPct = variableCostPct;
                    break;
            }

            CurrentQuestionIndex++;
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
