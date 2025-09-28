using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using FinancialChatBot.EnisaReport;
using FinancialChatBot.Models;
using FinancialChatBot.Servicios;
using FinancialChatBot.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


namespace FinancialChatBot.Servicios
{
    public class EnisaReportGenerator
    {
        MemoryStore memory = new();
        public static async Task GenerateReportAsync(string apiKey, string pathToBP, string pathToNewReport)
        {
            EnisaReportTemplate template = new EnisaReportTemplate();
            string bpContent = BusinessPlanReader.ExtractText(pathToBP);
            List<string> chunks = SplitIntoChunks(bpContent, 800);

            // 2. Crear embeddings y guardarlos en memoria
            var embeddings = await CreateEmbeddings(apiKey, chunks);
            MemoryStore memory = new();
            for (int i = 0; i < chunks.Count; i++)
                memory.Add(chunks[i], embeddings[i]);

            string outputPath = Path.Combine(pathToNewReport, "EnisaReport.docx");
            if (File.Exists(outputPath))
                return;
                //File.Delete(outputPath);

            foreach (var section in template.Sections)
            {
                WordWriter.AppendToWord(outputPath, WordWriter.AppendTitle(section.SectionName));
                foreach (var sub in section.SubSections)
                {
                    string relevantContent = await RetrieveRelevantChunks(apiKey, memory, sub.Title);
                    string prompt =
                        $"Redacta la sección '{sub.Title}' del informe ENISA.\n" +
                        $"Sigue estas pautas: {sub.Guidelines}\n" +
                        $"Máximo {sub.MaxChars} caracteres.\n" +
                        $"Información relevante del Business Plan:\n{relevantContent}\n" +
                        $"Escribe en tono formal y claro.";

                    sub.GeneratedContent = await OpenAiClient.SendRequest(apiKey, new List<Message>
                    {
                        new Message { role = "system", content = "Eres un analista experto en ENISA." },
                        new Message { role = "user", content = prompt }
                    });
                    if (sub.GeneratedContent == null)
                        throw new Exception("Request returned null.");
                    
                    WordWriter.AppendToWord(outputPath, WordWriter.AppendSubtitle(sub.Title));
                    WordWriter.AppendToWord(outputPath, WordWriter.AppendNormalText(sub.GeneratedContent));
                }
            }
        }
        private static List<string> SplitIntoChunks(string text, int maxChunkSize)
        {
            var chunks = new List<string>();
            for (int i = 0; i < text.Length; i += maxChunkSize)
            {
                int length = Math.Min(maxChunkSize, text.Length - i);
                chunks.Add(text.Substring(i, length));
            }
            return chunks;
        }

        public static async Task<List<float[]>> CreateEmbeddings(string apiKey, List<string> chunks)
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model = "text-embedding-3-large",
                input = chunks
            };

            string json = JsonSerializer.Serialize(requestBody);
            var response = await client.PostAsync(
                "https://api.openai.com/v1/embeddings",
                new StringContent(json, Encoding.UTF8, "application/json")
            );

            if (!response.IsSuccessStatusCode)
                throw new Exception(await response.Content.ReadAsStringAsync());

            string result = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(result);

            var embeddings = document.RootElement
                .GetProperty("data")
                .EnumerateArray()
                .Select(e => e.GetProperty("embedding").EnumerateArray().Select(v => v.GetSingle()).ToArray())
                .ToList();

            return embeddings;
        }

        public static double CosineSimilarity(float[] v1, float[] v2)
        {
            double dot = 0.0, norm1 = 0.0, norm2 = 0.0;
            for (int i = 0; i < v1.Length; i++)
            {
                dot += v1[i] * v2[i];
                norm1 += v1[i] * v1[i];
                norm2 += v2[i] * v2[i];
            }
            return dot / (Math.Sqrt(norm1) * Math.Sqrt(norm2));
        }

        public static async Task<string> RetrieveRelevantChunks(string apiKey, MemoryStore memory, string query)
        {
            var queryEmbedding = (await CreateEmbeddings(apiKey, new List<string> { query }))[0];

            var ranked = memory.Chunks
                .Select(c => new { c.chunk, score = CosineSimilarity(queryEmbedding, c.embedding) })
                .OrderByDescending(c => c.score)
                .Take(3) // Top 3 chunks
                .Select(c => c.chunk);

            return string.Join("\n", ranked);
        }
    }
}
