using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialChatBot.Utils
{
    public class ThresholdTable
    {
        public List<(decimal Threshold, int Score)> Rules { get; set; } = new();
        public int GetScore(decimal value)
        {
            // Buscar el último threshold menor o igual al valor
            var applicable = Rules
                .Where(r => value >= r.Threshold)
                .OrderByDescending(r => r.Threshold)
                .FirstOrDefault();

            return applicable.Score;
        }
    }

    public static class ThresHoldTables
    {
        public static readonly ThresholdTable Tacc5Anios = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
        {
            (0.00m, 9),
            (0.0072m, 18),
            (0.0144m, 27),
            (0.0216m, 36),
            (0.0288m, 45),
            (0.0360m, 55),
            (0.0432m, 64),
            (0.0504m, 73),
            (0.0576m, 82),
            (0.0648m, 91),
            (0.0720m, 100),
        }
        };

        // 2. Margen EBITDA (%)
        public static readonly ThresholdTable MargenEBITDA = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
        {
            (0.00m, 6),
            (0.0126m, 12),
            (0.0251m, 18),
            (0.0377m, 24),
            (0.0502m, 29),
            (0.0628m, 35),
            (0.0754m, 41),
            (0.0879m, 47),
            (0.1005m, 53),
            (0.1131m, 59),
            (0.1256m, 65),
            (0.1382m, 71),
            (0.1507m, 76),
            (0.1633m, 82),
            (0.1759m, 88),
            (0.1884m, 94),
            (0.2010m, 100),
        }
        };

        // 3. Margen neto (%)
        public static readonly ThresholdTable MargenNeto = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
        {
            (0.00m, 11),
            (0.0104m, 22),
            (0.0209m, 33),
            (0.0313m, 44),
            (0.0418m, 56),
            (0.0522m, 67),
            (0.0627m, 78),
            (0.0731m, 89),
            (0.0836m, 100),
        }
        };

        // 4. Rotación del activo (veces)
        public static readonly ThresholdTable RotacionActivo = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
        {
            (0.4m, 11),
            (0.9322m, 22),
            (1.4644m, 33),
            (1.9967m, 44),
            (2.5289m, 56),
            (3.0611m, 67),
            (3.5933m, 78),
            (4.1256m, 89),
            (4.6578m, 100),
        }
        };

        // 5. ROA (%)
        public static readonly ThresholdTable ROA = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
        {
            (0.00m, 11),
            (0.0305m, 22),
            (0.0609m, 33),
            (0.0914m, 44),
            (0.1218m, 56),
            (0.1523m, 67),
            (0.1827m, 78),
            (0.2132m, 89),
            (0.2436m, 100),
        }
        };

        // 6. Período medio de cobro vs Período medio de pago (días)
        public static readonly ThresholdTable PeriodoCobroVsPago = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
        {
            (0m, 14),
            (55.2514m, 29),
            (110.5028m, 43),
            (165.7542m, 57),
            (221.0056m, 71),
            (276.257m, 86),
            (335.084m, 100),
        }
        };

        // 7. Rotación de existencias (veces)
        public static readonly ThresholdTable RotacionExistencias = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
        {
            (1m, 13),
            (3.9997m, 25),
            (6.9994m, 38),
            (9.9991m, 50),
            (12.9988m, 63),
            (15.9985m, 75),
            (18.9982m, 88),
            (21.9979m, 100),
        }
        };
        public static readonly ThresholdTable liquidezTable = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
            {
                (0.5m, 9),
                (0.902m, 18),
                (1.304m, 27),
                (1.706m, 36),
                (2.108m, 45),
                (2.51m, 55),
                (2.912m, 64),
                (3.314m, 73),
                (3.716m, 82),
                (4.118m, 91),
                (4.52m, 100),
            }
        };
        public static readonly ThresholdTable solvenciaTable = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
            {
                (0.10m, 8),
                (0.1151m, 15),
                (0.1302m, 23),
                (0.1454m, 31),
                (0.1605m, 38),
                (0.1756m, 46),
                (0.1907m, 54),
                (0.2058m, 62),
                (0.2210m, 69),
                (0.2361m, 77),
                (0.2512m, 85),
                (0.2663m, 92),
                (0.2814m, 100),
            }
        };
        public static readonly ThresholdTable endeudamientoTable = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
            {
                (0.00m, 100),
                (0.09m, 92),
                (0.1492m, 85),
                (0.2083m, 77),
                (0.2675m, 69),
                (0.3267m, 62),
                (0.3858m, 54),
                (0.4450m, 46),
                (0.5042m, 38),
                (0.5633m, 31),
                (0.6225m, 23),
                (0.6817m, 15),
                (0.7408m, 8),
                (0.80m, 0),
            }
        };
        public static readonly ThresholdTable coberturaDeudaFinancieraTable = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
            {
                (0m, 100),
                (1m, 91),
                (2.3017m, 82),
                (3.6033m, 73),
                (4.905m, 64),
                (6.2066m, 55),
                (7.5083m, 45),
                (8.81m, 36),
                (10.1116m, 27),
                (11.4133m, 18),
                (12.7149m, 9),
                (14.0166m, 0),
            }
        };

        // 5. Cobertura de los gastos financieros netos (veces)
        public static readonly ThresholdTable coberturaGastosFinancierosTable = new ThresholdTable
        {
            Rules = new List<(decimal, int)>
            {
                (1m, 8),
                (2.105m, 15),
                (3.21m, 23),
                (4.315m, 31),
                (5.42m, 38),
                (6.525m, 46),
                (7.63m, 54),
                (8.735m, 62),
                (9.84m, 69),
                (10.945m, 77),
                (12.05m, 85),
                (13.155m, 92),
                (14.26m, 100),
            }
        };
        
    }
}
