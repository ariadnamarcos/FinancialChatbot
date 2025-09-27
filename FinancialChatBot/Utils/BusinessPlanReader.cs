using System;
using System.IO;
using System.Text;
using UglyToad.PdfPig;
public class BusinessPlanData
{
    public string? FilePath { get; set; }
    public string? Content { get; set; }
}

public class BusinessPlanReader
{
public static string ExtractText(string pdfPath)
{
    var sb = new StringBuilder();
    using (var document = PdfDocument.Open(pdfPath))
    {
        foreach (var page in document.GetPages())
        {
            sb.AppendLine(page.Text);
        }
    }
    return sb.ToString();
}

}
