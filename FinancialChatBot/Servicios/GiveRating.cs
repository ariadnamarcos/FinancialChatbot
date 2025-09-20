using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Vml.Office;
using FinancialChatBot.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialChatBot.Servicios
{
    public class GiveRating
    {
        public static decimal TACC_5_ANOS = 3.26m;
        public static decimal MARGEN_EBITDA = 5.50m;
        public static decimal MARGEN_NETO = 11.57m;
        public static decimal ROTACION_DE_ACTIVOS = 3.83m;
        public static decimal ROA = 1.77m;
        public static decimal PAGO_VS_COBRO = 5.24m;
        public static decimal ROTACION_EXISTENCIAS = 6.95m;
        public static decimal LIQUIDEZ = 8.81m;
        public static decimal SOLVENCIA = 7.90m;
        public static decimal ENDEUDAMIENTO = 17.10m;
        public static decimal COBERTURA_DEUDA_FINANCIERA = 14.49m;
        public static decimal COBERTURA_GASTO_FINANCIERO = 13.58m;


        public static int AddTotalScore(Scores scores)
        {
            decimal puntuacionHistorica = scores.TACC_5_ANOS * TACC_5_ANOS
                + scores.Margen_EBITDA * MARGEN_EBITDA
                + scores.Margen_Neto * MARGEN_NETO
                + scores.Rotacion_de_activos * ROTACION_DE_ACTIVOS
                + scores.ROA * ROA
                + scores.Periodo_pago_vs_cobro * PAGO_VS_COBRO
                + scores.Rotacion_de_existencias * ROTACION_EXISTENCIAS
                + scores.Liquidez * LIQUIDEZ
                + scores.Solvencia * SOLVENCIA
                + scores.Endeudamiento * ENDEUDAMIENTO
                + scores.Cobertura_deuda_financiera * COBERTURA_DEUDA_FINANCIERA
                + scores.Cobertura_gasto_financiero * COBERTURA_GASTO_FINANCIERO;

            return (int)(puntuacionHistorica / 100);
        }

        public static string GetFinalRating(double score)
        {
            return RatingTable.GeneralRating.GetRating((decimal)score);
        }
        public static Boolean isAccepted(double score)
        {
            if (score <= 23)
                return false;
            return true;
        }

    }
    public class RatingTable
    {
        public List<(decimal Min, decimal Max, string Rating)> Rules { get; set; } = new();
        public string GetRating(decimal score)
        {
            var applicable = Rules.FirstOrDefault(r => score >= r.Min && score < r.Max);
            return applicable.Rating ?? "N/A";
        }

        public static readonly RatingTable GeneralRating = new RatingTable
        {
            Rules = new List<(decimal, decimal, string)>
            {
                (0, 16, "D3"),
                (16, 21, "D2"),
                (21, 23, "D1"),
                (23, 27, "C3"),
                (27, 33, "C2"),
                (33, 39, "C1"),
                (39, 43, "B3"),
                (43, 48, "B2"),
                (48, 53, "B1"),
                (53, 63, "A3"),
                (63, 73, "A2"),
                (73, 101, "A1"), // 101 para incluir 100
            }
        };
    }
    


    }
