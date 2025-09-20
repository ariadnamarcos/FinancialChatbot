using ClosedXML.Excel;
using DocumentFormat.OpenXml.ExtendedProperties;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FinancialChatBot.Utils
{

    public class PreAnalysisData
    {
        public string companyName { get; set; } = "";
        public string? companyWebPage { get; set; }
        public DateTime constitutionDate { get; set; }
        public string CNAE { get; set; } = "";
        public string companyDescription { get; set; } = "";
        public string BusinessModel { get; set; } = "";
        public bool CommerciallyActive { get; set; }
        public DateTime? dateOfStartRevenue { get; set; }
        public double Revenue_2024 { get; set; }
        public double EarningsOrLosses2024 { get; set; }
        public bool shareHoldersMostlyOver40 { get; set; }
        public bool shareHoldersMostlyWomen { get; set; }
        public bool SingularShareHolderOver50Percent { get; set; }
        public bool? sameHoldingOrGroup { get; set; } // related to previous question
        public bool foreignShareHolders { get; set; }
        public double? percentageOfForeignShares { get; set; } // related to previous question
        public bool capitalRaiseLast6Months { get; set; }
        public double? capitalRaiseAmount { get; set; } // related to previous question
        public double futureCapitalRaiseAmount { get; set; }
        public DateTime futureCRDate { get; set; } // related to previous question
        public DateTime? dateOfCR { get; set; } // related to previous question
        public int employees { get; set; } 
        public int autonomicEmployees { get; set; } 
        public int developmentEmployees { get; set; } 
        public bool foundersAreEmployees { get; set; }
        public bool previousEnisa { get; set; }
        public double? currentDebtWithEnisa { get; set; }
        public bool missedPayments { get; set; }
        public bool upToDateSS { get; set; }
        public bool upToDateHacienda { get; set; }
        public bool upToDateAllFinancialEntities { get; set; }
        public bool financialAudit { get; set; }

    }
    public class PreAnalysisFormReader
    {
        public static PreAnalysisData ReadExcel(string pathToExcelForm)
        {
            if (pathToExcelForm == null || !File.Exists(pathToExcelForm))
            {
                throw new ArgumentNullException("Form path is null or does not exist");
            }
            string extension = Path.GetExtension(pathToExcelForm);
            if (Path.GetExtension(pathToExcelForm) != ".xlsx")
                throw new InvalidDataException("Formmust be .xlsx");
            PreAnalysisData data = new PreAnalysisData();

            using (var workbook = new XLWorkbook(pathToExcelForm))
            {
                var form = workbook.Worksheet("Hoja 1");
                data.companyName = form.Cell("C6").GetString();
                var cell = form.Cell("C7");
                if (!cell.IsEmpty())
                    data.companyWebPage = cell.GetString();
                else data.companyWebPage = null;
                data.constitutionDate = form.Cell("C8").GetDateTime();
                data.CNAE = form.Cell("C9").GetString();
                data.companyDescription = form.Cell("C10").GetString();
                data.BusinessModel = form.Cell("C11").GetString();
                data.CommerciallyActive = GetBoolFromYesNo(form.Cell("C14"));
                bool aux = form.Cell("C15").TryGetValue(out DateTime dt);
                if (aux)
                    data.dateOfStartRevenue = dt;
                data.Revenue_2024 = form.Cell("C16").GetDouble();
                data.EarningsOrLosses2024 = form.Cell("C17").GetDouble();
                data.shareHoldersMostlyOver40 = GetBoolFromYesNo(form.Cell("C20"));
                data.shareHoldersMostlyWomen = GetBoolFromYesNo(form.Cell("C21"));
                data.SingularShareHolderOver50Percent = GetBoolFromYesNo(form.Cell("C22"));
                try
                {
                    data.sameHoldingOrGroup = GetBoolFromYesNo(form.Cell("C23"));
                }
                catch (Exception)
                {
                    data.sameHoldingOrGroup = null;
                }
                data.foreignShareHolders = GetBoolFromYesNo(form.Cell("C24"));
                if (double.TryParse(form.Cell("C25").GetString(), out double value))
                    data.percentageOfForeignShares = value;
                else
                    data.percentageOfForeignShares = null;
                data.capitalRaiseLast6Months = GetBoolFromYesNo(form.Cell("C27"));
                if (double.TryParse(form.Cell("C28").GetString(), out double amount))
                    data.capitalRaiseAmount = amount;
                else
                    data.capitalRaiseAmount = null;
                data.futureCapitalRaiseAmount = form.Cell("C31").GetDouble();
                aux = form.Cell("C32").TryGetValue(out DateTime futureDt);
                if (aux)
                    data.futureCRDate = futureDt;
                data.employees = (int)form.Cell("C38").GetDouble();
                data.autonomicEmployees = (int)form.Cell("C39").GetDouble();
                data.developmentEmployees = (int)form.Cell("C40").GetDouble();
                data.foundersAreEmployees = GetBoolFromYesNo(form.Cell("C41"));
                data.previousEnisa = GetBoolFromYesNo(form.Cell("C47"));
                if (double.TryParse(form.Cell("C51").GetString(), out double am))
                    data.currentDebtWithEnisa = am;
                else
                    data.currentDebtWithEnisa = null;
                data.missedPayments = GetBoolFromYesNo(form.Cell("C54"));
                data.upToDateSS = GetBoolFromYesNo(form.Cell("C58"));
                data.upToDateHacienda = GetBoolFromYesNo(form.Cell("C59"));
                data.upToDateAllFinancialEntities = GetBoolFromYesNo(form.Cell("C60"));
                data.financialAudit = GetBoolFromYesNo(form.Cell("C61"));
            }
            return data;
        }
        public static bool GetBoolFromYesNo(IXLCell cell)
        {
            if (cell == null) throw new ArgumentNullException(nameof(cell));
            string res = cell.GetString().Trim().ToLower();
            if (res == "si" || res == "sí" || res == "yes" || res == "s" || res == "y")
                return true;
            else if (res == "no" || res == "n")
                return false;
            else throw new InvalidDataException(res + "is not a valid response");
        }
        public static KeyValuePair<bool, string> isFormAccepted(PreAnalysisData data)
        {
            bool isAccepted = true;
            string response = "";
            if (data.BusinessModel.ToLower() != "no" &&
                data.BusinessModel.ToLower() != "n")
            {
                isAccepted = false;
                response = "Enisa does not consider this type of " +
                    "Business Model as suitable." + Environment.NewLine;
            }
            if (!data.capitalRaiseLast6Months && data.futureCapitalRaiseAmount == 0)
            {
                isAccepted = false;
                response += "In order to be considered for Enisa's" +
                    "loan you need to have an incoming Capital Raise amount, or have had it within the last " +
                    "six months." + Environment.NewLine;
            }
            if (data.currentDebtWithEnisa > 300000 && !data.financialAudit)
            {
                isAccepted = false;
                response += "You are not allowed to have more than 300.000€ of current debt with" +
                    "Enisa unless your accounts are financially Audited." + Environment.NewLine;
            }
            if (!data.upToDateAllFinancialEntities || !data.upToDateHacienda ||
                !data.upToDateSS)
            {
                isAccepted = false;
                response += "You need to be up to date with Social security, Hacienda and all other " +
                    "financial entities to be considered." + Environment.NewLine;
            }
            KeyValuePair<bool, string> kvp = new KeyValuePair<bool, string>(isAccepted, response);
            return kvp;

        }
    }
}
