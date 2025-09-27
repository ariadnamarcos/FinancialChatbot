using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialChatBot.EnisaReport
{
    public class EnisaSection
    {
        public string SectionName { get; set; }            // Ej: "Información de la sociedad"
        public List<EnisaSubSection> SubSections { get; set; }

        public EnisaSection(string sectionName)
        {
            SectionName = sectionName;
            SubSections = new List<EnisaSubSection>();
        }

        public void AddSubSection(string title, int maxChars, string guidelines)
        {
            SubSections.Add(new EnisaSubSection(title, maxChars, guidelines));
        }
    }
    public class EnisaSubSection
    {
        public string Title { get; set; }              // Ej: "1.1 Breve descripción de la sociedad"
        public string Guidelines { get; set; }         // Pautas de la plantilla
        public int MaxChars { get; set; }         // Pautas de la plantilla
        public string? GeneratedContent { get; set; }  // Texto generado por GPT

        public EnisaSubSection(string title, int maxChars, string guidelines)
        {
            Title = title;
            Guidelines = guidelines;
            MaxChars = maxChars;
        }
    }
}
