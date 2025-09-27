using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace FinancialChatBot.Utils
{
    public class WordWriter
    {
        public static void AppendToWord(string filePath, Paragraph content)
        {
            if (!File.Exists(filePath))
            {
                using (WordprocessingDocument doc = WordprocessingDocument.Create(filePath,
                        DocumentFormat.OpenXml.WordprocessingDocumentType.Document))
                {
                    doc.AddMainDocumentPart();
                    if (doc.MainDocumentPart == null)
                        throw new InvalidOperationException("Document could not be created");
                    doc.MainDocumentPart.Document = new Document(new Body());
                }
            }
            using (WordprocessingDocument doc = WordprocessingDocument.Open(filePath, true))
            {
                if (doc.MainDocumentPart == null)
                {
                    doc.AddMainDocumentPart();
                    doc.MainDocumentPart.Document = new Document(new Body());
                }

                Body body = doc.MainDocumentPart.Document.Body ?? new Body();
                doc.MainDocumentPart.Document.Body = body;

                body.AppendChild(content);

                body.AppendChild(new Paragraph(new Run(new Break())));

                doc.MainDocumentPart.Document.Save();
            }
        }
        public static Paragraph AppendTitle(string text)
        {
            return CreateFormattedParagraph(text, 32, bold: true, italic: false, alignment: "center");
        }

        public static Paragraph AppendSubtitle(string text)
        {
            return CreateFormattedParagraph(text, 26, bold: true, italic: false, alignment: "left");
        }

        public static Paragraph AppendNormalText(string text)
        {
            return CreateFormattedParagraph(text, 22, bold: false, italic: false, alignment: "both");
        }

        public static Paragraph AppendItalicNote(string text)
        {
            return CreateFormattedParagraph(text, 20, bold: false, italic: true, alignment: "left");
        }

        // -------------------------
        // 🔹 BASE GENÉRICA
        // -------------------------
        private static Paragraph CreateFormattedParagraph(
            string text,
            int fontSize,
            bool bold,
            bool italic,
            string alignment)
        {
            RunProperties runProps = new RunProperties();
            runProps.Append(new FontSize { Val = fontSize.ToString() });

            if (bold)
                runProps.Append(new Bold());

            if (italic)
                runProps.Append(new Italic());

            Run run = new Run();
            run.Append(runProps);
            run.Append(new Text(text));

            Paragraph paragraph = new Paragraph(run);
            paragraph.ParagraphProperties = new ParagraphProperties(
                new Justification
                {
                    Val = alignment switch
                    {
                        "center" => JustificationValues.Center,
                        "right" => JustificationValues.Right,
                        "both" => JustificationValues.Both,
                        _ => JustificationValues.Left
                    }
                }
            );

            return paragraph;
        }
    }
}
