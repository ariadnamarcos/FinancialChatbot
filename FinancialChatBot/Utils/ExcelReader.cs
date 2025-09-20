using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Sources;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Math;
using DocumentFormat.OpenXml.Office2016.Presentation.Command;
using DocumentFormat.OpenXml.Spreadsheet;
using FinancialChatBot.Servicios;

namespace FinancialChatBot.Utils
{
    public class EstadosFinancieros // valores extraídos de los estados financieros
    {
        public Dictionary<int, decimal> Ventas { get; set; } = new();
        public Dictionary<int, decimal> Activo_corriente { get; set; } = new();
        public Dictionary<int, decimal> Activo { get; set; } = new();
        public Dictionary<int, decimal> Pasivo_corriente { get; set; } = new();
        public Dictionary<int, decimal> Pasivo { get; set; } = new();
        public Dictionary<int, decimal> Deuda_Corto_Plazo { get; set; } = new();
        public Dictionary<int, decimal> Deuda_Largo_Plazo { get; set; } = new();
        public Dictionary<int, decimal> Tesoreria_y_liquidez { get; set; } = new();
        public Dictionary<int, decimal> Resultado_del_ejercicio { get; set; } = new();
        public Dictionary<int, decimal> Patrimonio_neto { get; set; } = new();
        public Dictionary<int, decimal> Existencias { get; set; } = new();
        public Dictionary<int, decimal> Gasto_Financiero { get; set; } = new();
        public Dictionary<int, decimal> Resultado_explotacion { get; set; } = new();
        public Dictionary<int, decimal> Aprovisionamientos { get; set; } = new();
        public Dictionary<int, decimal> Deudores_comerciales { get; set; } = new();
        public Dictionary<int, decimal> Acreedores_comerciales { get; set; } = new();
        public Dictionary<int, decimal> Otros_gastos_explotacion { get; set; } = new();
        public Dictionary<int, decimal> EBIT { get; set; } = new();
    }
    public class Calculos
    {
        public Dictionary<int, decimal> TACC_5_ANOS { get; set; } = new();
        public Dictionary<int, decimal> Margen_Neto { get; set; } = new();
        public Dictionary<int, decimal> Rotacion_de_activos { get; set; } = new();
        public Dictionary<int, decimal> Periodo_medio_pago { get; set; } = new();
        public Dictionary<int, decimal> Periodo_medio_cobro { get; set; } = new();
        public Dictionary<int, decimal> ROA { get; set; } = new();
        public Dictionary<int, decimal> Rotacion_de_existencias { get; set; } = new();
        public Dictionary<int, decimal> Liquidez { get; set; } = new();
        public Dictionary<int, decimal> Solvencia { get; set; } = new();
        public Dictionary<int, decimal> Endeudamiento { get; set; } = new();
        public Dictionary<int, decimal> Cobertura_deuda_financiera { get; set; } = new();
        public Dictionary<int, decimal> Cobertura_gasto_financiero { get; set; } = new();
        public Dictionary<int, decimal> Deuda_financiera_bruta { get; set; } = new();
        public Dictionary<int, decimal> EBITDA_margen { get; set; } = new();
        public Dictionary<int, decimal> EBITDA { get; set; } = new();

    }
    public class Ratios
    {
        public decimal TACC_5_ANOS { get; set; } = new();
        public decimal Margen_EBITDA { get; set; } = new();
        public decimal Margen_Neto { get; set; } = new();
        public decimal Rotacion_de_activos { get; set; } = new();
        public decimal Periodo_pago_vs_cobro { get; set; } = new();
        public decimal ROA { get; set; } = new();
        public decimal Rotacion_de_existencias { get; set; } = new();
        public decimal Liquidez { get; set; } = new();
        public decimal Endeudamiento { get; set; } = new();
        public decimal Cobertura_deuda_financiera { get; set; } = new();
        public decimal Cobertura_gasto_financiero { get; set; } = new();
        public decimal Solvencia { get; set; } = new();
    }

    public class Scores
    {
        public int TACC_5_ANOS { get; set; } = new();
        public int Margen_EBITDA { get; set; } = new();
        public int Margen_Neto { get; set; } = new();
        public int Rotacion_de_activos { get; set; } = new();
        public int Periodo_pago_vs_cobro { get; set; } = new();
        public int ROA { get; set; } = new();
        public int Rotacion_de_existencias { get; set; } = new();
        public int Liquidez { get; set; } = new();
        public int Endeudamiento { get; set; } = new();
        public int Cobertura_deuda_financiera { get; set; } = new();
        public int Cobertura_gasto_financiero { get; set; } = new();
        public int Solvencia { get; set; } = new();
    }

    public class ExcelReader
    {
        public static EstadosFinancieros ReadExcelSheet(string pathToExcel, int firstFiscalYear,
            int secondFiscalYear)
        {
            string extension = Path.GetExtension(pathToExcel);
            if (Path.GetExtension(pathToExcel) != ".xlsx")
                throw new InvalidDataException("MODELO 200 must be .xlsx");
            EstadosFinancieros eeff = new EstadosFinancieros();

            using (var workbook = new XLWorkbook(pathToExcel))
            {
                var modelo200 = workbook.Worksheet("Hoja 1");
                eeff.Ventas[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G5"));
                eeff.Ventas[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I5"));
                eeff.Activo[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G58"));
                eeff.Activo[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I58"));
                eeff.Activo_corriente[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G49"));
                eeff.Activo_corriente[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I49"));
                eeff.Pasivo_corriente[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G91"));
                eeff.Pasivo_corriente[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I91"));
                eeff.Patrimonio_neto[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G60"));
                eeff.Patrimonio_neto[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I60"));
                eeff.Resultado_del_ejercicio[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G36"));
                eeff.Resultado_del_ejercicio[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I36"));
                eeff.Deuda_Largo_Plazo[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G77"));
                eeff.Deuda_Largo_Plazo[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I77"));
                eeff.Deuda_Corto_Plazo[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G94"));
                eeff.Deuda_Corto_Plazo[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I94"));
                eeff.Existencias[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G51"));
                eeff.Existencias[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I51"));
                eeff.Tesoreria_y_liquidez[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G56"));
                eeff.Tesoreria_y_liquidez[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I56"));
                eeff.Gasto_Financiero[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G23"));
                eeff.Gasto_Financiero[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I23"));
                eeff.Resultado_explotacion[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G20"));
                eeff.Resultado_explotacion[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I20"));
                eeff.Aprovisionamientos[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G13"));
                eeff.Aprovisionamientos[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I13"));
                eeff.Deudores_comerciales[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G52"));
                eeff.Deudores_comerciales[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I52"));
                eeff.Acreedores_comerciales[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G102"));
                eeff.Acreedores_comerciales[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I102"));
                eeff.Otros_gastos_explotacion[firstFiscalYear] = GetDecimalOrZero(modelo200.Cell("G12"));
                eeff.Otros_gastos_explotacion[secondFiscalYear] = GetDecimalOrZero(modelo200.Cell("I12"));
            }
            return eeff;
        }

        public static void PrintEstadosFinancieros(EstadosFinancieros eeff)
        {
            var props = typeof(EstadosFinancieros).GetProperties();

            foreach (var prop in props)
            {
                var value = prop.GetValue(eeff);

                if (value is Dictionary<int, decimal> dict)
                {
                    Console.WriteLine($"=== {prop.Name} ===");
                    foreach (var kvp in dict)
                    {
                        Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                    }
                }
            }
        }

        public static decimal GetDecimalOrZero(IXLCell cell)
        {
            if (cell == null || cell.IsEmpty()) return 0m;

            if (decimal.TryParse(cell.GetValue<string>(), out decimal result))
                return result;

            return 0m;
        }

        public static bool IsNullOrEmpty(EstadosFinancieros eeff)
        {
            bool isEmpty = true;
            var props = typeof(EstadosFinancieros).GetProperties();
            foreach (var prop in props)
            {
                var value = prop.GetValue(eeff);

                if (value is Dictionary<int, decimal> dict)
                {
                    foreach (var kvp in dict)
                    {
                        if (kvp.Value != 0 && kvp.Value != 0m)
                            isEmpty = false;
                    }
                }
            }
            return isEmpty;
        }
        public static Calculos CalculateFormulas(EstadosFinancieros eeff, int firstFiscalYear,
            int secondFiscalYear)
        {
            if (IsNullOrEmpty(eeff))
                throw new NullReferenceException("All values can not be null");

            var calculos = new Calculos();
            //analisis economico
            calculos.TACC_5_ANOS[firstFiscalYear] = 0;
            calculos.TACC_5_ANOS[secondFiscalYear] =
            eeff.Ventas[firstFiscalYear] == 0
            ? 0
            : (eeff.Ventas[secondFiscalYear] / eeff.Ventas[firstFiscalYear]) - 1;
            calculos.EBITDA[firstFiscalYear] = (eeff.Resultado_explotacion[firstFiscalYear] -
                eeff.Aprovisionamientos[firstFiscalYear]);
            calculos.EBITDA[secondFiscalYear] = (eeff.Resultado_explotacion[secondFiscalYear] -
                eeff.Aprovisionamientos[secondFiscalYear]);
            calculos.EBITDA_margen[firstFiscalYear] = calculos.EBITDA[firstFiscalYear]
                / eeff.Ventas[firstFiscalYear];
            calculos.EBITDA_margen[secondFiscalYear] = calculos.EBITDA[secondFiscalYear]
                / eeff.Ventas[secondFiscalYear];
            calculos.Margen_Neto[firstFiscalYear] = eeff.Ventas[firstFiscalYear] == 0
                ? (decimal)-0.01m
                : eeff.Resultado_del_ejercicio[firstFiscalYear] / eeff.Ventas[firstFiscalYear];
            calculos.Margen_Neto[secondFiscalYear] = eeff.Ventas[secondFiscalYear] == 0
                ? (decimal)-0.01m
                : eeff.Resultado_del_ejercicio[secondFiscalYear] / eeff.Ventas[secondFiscalYear];
            calculos.Rotacion_de_activos[firstFiscalYear] = eeff.Ventas[firstFiscalYear] /
                eeff.Activo[firstFiscalYear];
            calculos.Rotacion_de_activos[secondFiscalYear] = eeff.Ventas[secondFiscalYear] /
                eeff.Activo[secondFiscalYear];
            calculos.ROA[firstFiscalYear] = eeff.Resultado_explotacion[firstFiscalYear] /
                eeff.Activo[firstFiscalYear];
            calculos.ROA[secondFiscalYear] = eeff.Resultado_explotacion[secondFiscalYear] /
                eeff.Activo[secondFiscalYear];
            calculos.Periodo_medio_cobro[firstFiscalYear] =
                 eeff.Ventas[firstFiscalYear] == 0
                 ? 0
                 : (eeff.Deudores_comerciales[firstFiscalYear] / eeff.Ventas[firstFiscalYear]) * 365;
            calculos.Periodo_medio_cobro[secondFiscalYear] =
                 eeff.Ventas[secondFiscalYear] == 0
                 ? 0
                 : (eeff.Deudores_comerciales[secondFiscalYear] / eeff.Ventas[secondFiscalYear]) * 365;
            calculos.Periodo_medio_pago[firstFiscalYear] = (eeff.Acreedores_comerciales[firstFiscalYear]
                / Decimal.Abs(eeff.Aprovisionamientos[firstFiscalYear] +
                eeff.Otros_gastos_explotacion[firstFiscalYear])) * 365;
            calculos.Periodo_medio_pago[secondFiscalYear] = (eeff.Acreedores_comerciales[secondFiscalYear]
                / Decimal.Abs(eeff.Aprovisionamientos[secondFiscalYear] +
                eeff.Otros_gastos_explotacion[secondFiscalYear])) * 365;
            calculos.Rotacion_de_existencias[firstFiscalYear] =
                eeff.Existencias[firstFiscalYear] == 0
                ? 21.9979m
                : -(eeff.Aprovisionamientos[firstFiscalYear] / eeff.Aprovisionamientos[firstFiscalYear]);
            calculos.Rotacion_de_existencias[secondFiscalYear] =
                eeff.Existencias[secondFiscalYear] == 0
                ? 21.9979m
                : -(eeff.Aprovisionamientos[secondFiscalYear] / eeff.Aprovisionamientos[secondFiscalYear]);
            // analisis financiero

            calculos.Liquidez[firstFiscalYear] =
                eeff.Pasivo_corriente[firstFiscalYear] == 0
                ? (decimal)4.52
                : ((eeff.Activo_corriente[firstFiscalYear] -
                eeff.Existencias[firstFiscalYear]) / eeff.Pasivo_corriente[firstFiscalYear]);
            calculos.Liquidez[secondFiscalYear] =
                eeff.Pasivo_corriente[secondFiscalYear] == 0
                ? (decimal)4.52
                : ((eeff.Activo_corriente[secondFiscalYear] -
                eeff.Existencias[secondFiscalYear]) / eeff.Pasivo_corriente[secondFiscalYear]);
            calculos.Solvencia[firstFiscalYear] = eeff.Patrimonio_neto[firstFiscalYear] /
                eeff.Activo[firstFiscalYear];
            calculos.Solvencia[secondFiscalYear] = eeff.Patrimonio_neto[secondFiscalYear] /
                eeff.Activo[secondFiscalYear];
            calculos.Deuda_financiera_bruta[firstFiscalYear] = eeff.Deuda_Corto_Plazo[firstFiscalYear] +
                eeff.Deuda_Largo_Plazo[firstFiscalYear];
            calculos.Deuda_financiera_bruta[secondFiscalYear] = eeff.Deuda_Corto_Plazo[secondFiscalYear] +
                eeff.Deuda_Largo_Plazo[secondFiscalYear];
            calculos.Endeudamiento[firstFiscalYear] = calculos.Deuda_financiera_bruta[firstFiscalYear]
                / (calculos.Deuda_financiera_bruta[firstFiscalYear] + eeff.Patrimonio_neto[firstFiscalYear]);
            calculos.Endeudamiento[secondFiscalYear] = calculos.Deuda_financiera_bruta[secondFiscalYear]
                / (calculos.Deuda_financiera_bruta[secondFiscalYear] + eeff.Patrimonio_neto[secondFiscalYear]);
            calculos.Cobertura_deuda_financiera[firstFiscalYear] =
                (calculos.Deuda_financiera_bruta[firstFiscalYear] - eeff.Tesoreria_y_liquidez[firstFiscalYear]) < 0
                ? 0
                : calculos.EBITDA[firstFiscalYear] < 0
                ? (decimal)14.0166
                :
                (calculos.Deuda_financiera_bruta[firstFiscalYear] - eeff.Tesoreria_y_liquidez[firstFiscalYear])
                / calculos.EBITDA[firstFiscalYear];
            calculos.Cobertura_deuda_financiera[secondFiscalYear] =
                (calculos.Deuda_financiera_bruta[secondFiscalYear] - eeff.Tesoreria_y_liquidez[secondFiscalYear]) < 0
                ? 0
                : calculos.EBITDA[secondFiscalYear] < 0
                ? (decimal)14.0166
                :
                (calculos.Deuda_financiera_bruta[secondFiscalYear] - eeff.Tesoreria_y_liquidez[secondFiscalYear])
                / calculos.EBITDA[secondFiscalYear];
            calculos.Cobertura_gasto_financiero[firstFiscalYear] =
                calculos.EBITDA[firstFiscalYear] <= 0
                ? 0
                : eeff.Gasto_Financiero[firstFiscalYear] >= 0
                ? 14.26m
                :
                calculos.EBITDA[firstFiscalYear]
                / Decimal.Abs(eeff.Gasto_Financiero[firstFiscalYear]);
            calculos.Cobertura_gasto_financiero[secondFiscalYear] =
                calculos.EBITDA[secondFiscalYear] <= 0
                ? 0
                : eeff.Gasto_Financiero[secondFiscalYear] >= 0
                ? 14.26m
                : calculos.EBITDA[secondFiscalYear]
                / Decimal.Abs(eeff.Gasto_Financiero[secondFiscalYear]);

            return calculos;
        }

        public static Ratios CalculateRatios(Calculos calculos, int firstFiscalYear, int secondFiscalYear)
        {
            var ratios = new Ratios();
            ratios.TACC_5_ANOS = calculos.TACC_5_ANOS[firstFiscalYear] * 0.65m + 
                calculos.TACC_5_ANOS[secondFiscalYear] * 0.35m;
            ratios.Margen_EBITDA = calculos.EBITDA_margen[firstFiscalYear] * 0.65m +
                calculos.EBITDA_margen[secondFiscalYear] * 0.35m;
            ratios.Margen_Neto = calculos.Margen_Neto[firstFiscalYear] * 0.65m +
                calculos.Margen_Neto[secondFiscalYear] * 0.35m;
            ratios.Rotacion_de_activos = calculos.Rotacion_de_activos[firstFiscalYear] * 0.65m +
                calculos.Rotacion_de_activos[secondFiscalYear] * 0.35m;
            ratios.ROA = calculos.ROA[firstFiscalYear] * 0.65m + calculos.ROA[secondFiscalYear] * 0.35m;
            ratios.Periodo_pago_vs_cobro = (calculos.Periodo_medio_pago[firstFiscalYear] -
                calculos.Periodo_medio_cobro[firstFiscalYear]) * 0.65m +
                (calculos.Periodo_medio_pago[secondFiscalYear] -
                calculos.Periodo_medio_cobro[secondFiscalYear]) * 0.35m;
            ratios.Rotacion_de_existencias = calculos.Rotacion_de_existencias[firstFiscalYear] * 0.65m +
                calculos.Rotacion_de_existencias[secondFiscalYear] * 0.35m;
            ratios.Liquidez = calculos.Liquidez[firstFiscalYear] * 0.35m +
                calculos.Liquidez[secondFiscalYear] * 0.65m;
            ratios.Solvencia = calculos.Solvencia[firstFiscalYear] * 0.35m +
                calculos.Solvencia[secondFiscalYear] * 0.65m;
            ratios.Endeudamiento = calculos.Endeudamiento[firstFiscalYear] * 0.35m +
                calculos.Endeudamiento[secondFiscalYear] * 0.65m;
            ratios.Cobertura_deuda_financiera = calculos.Cobertura_deuda_financiera[firstFiscalYear] * 0.35m +
                calculos.Cobertura_deuda_financiera[secondFiscalYear] * 0.65m;
            ratios.Cobertura_gasto_financiero = calculos.Cobertura_gasto_financiero[firstFiscalYear] * 0.35m +
                calculos.Cobertura_gasto_financiero[secondFiscalYear] * 0.65m;
            return ratios;
        }
        public static Scores GetScores(Ratios ratios)
        {
            Scores scores = new Scores();
            scores.TACC_5_ANOS = ThresHoldTables.Tacc5Anios.GetScore(ratios.TACC_5_ANOS);
            scores.Margen_EBITDA = ThresHoldTables.MargenEBITDA.GetScore(ratios.Margen_EBITDA);
            scores.Margen_Neto = ThresHoldTables.MargenNeto.GetScore(ratios.Margen_Neto);
            scores.Rotacion_de_activos = ThresHoldTables.RotacionActivo.GetScore(ratios.Rotacion_de_activos);
            scores.Periodo_pago_vs_cobro = ThresHoldTables.PeriodoCobroVsPago.GetScore(ratios.Periodo_pago_vs_cobro);
            scores.ROA = ThresHoldTables.ROA.GetScore(ratios.ROA);
            scores.Rotacion_de_existencias = ThresHoldTables.RotacionExistencias.GetScore(ratios.Rotacion_de_existencias);
            scores.Liquidez = ThresHoldTables.liquidezTable.GetScore(ratios.Liquidez);
            scores.Endeudamiento = ThresHoldTables.endeudamientoTable.GetScore(ratios.Endeudamiento);
            scores.Cobertura_deuda_financiera = ThresHoldTables.coberturaDeudaFinancieraTable.GetScore(ratios.Cobertura_deuda_financiera);
            scores.Cobertura_gasto_financiero = ThresHoldTables.coberturaGastosFinancierosTable.GetScore(ratios.Cobertura_gasto_financiero);
            scores.Solvencia = ThresHoldTables.solvenciaTable.GetScore(ratios.Solvencia);
            return scores;
        }
    }
}
