using FinancialChatBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FinancialChatBot.Servicios
{
    public static class OpenAiClient
    {
        public static async Task<string> SendRequest(string apiKey, List<Message> messages, string model = "gpt-5-mini")
        {
            using (var client = new HttpClient() { Timeout = TimeSpan.FromMinutes(5) })
            {
                client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
                var requestBody = new { model, messages };
                string json = JsonSerializer.Serialize(requestBody);

                var response = await client.PostAsync(
                    "https://api.openai.com/v1/chat/completions",
                    new StringContent(json, Encoding.UTF8, "application/json")
                );

                if (!response.IsSuccessStatusCode)
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"Error: {response.StatusCode} - {errorMsg}");
                    return "Sorry, there was a problem contacting the AI service.";
                }

                string result = await response.Content.ReadAsStringAsync();
                using var document = JsonDocument.Parse(result);

                return document.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString() ?? "";
            }
            
        }
    }

}
