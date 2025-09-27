using DocumentFormat.OpenXml.Spreadsheet;
using FinancialChatBot.Models;
using FinancialChatBot.Utils;
using FinancialChatBot.Servicios;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Json;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

namespace FinancialChatBot
{
    public class FinancialChatbot
    {
        protected static string? apiKey = Environment.GetEnvironmentVariable("OPENAI_APIKEY");
        private static Dictionary<State, Func<string, Task<string>>> stateHandlers = new();
        private static string? lastBusinessPlanPath = null;
        private static readonly Dictionary<State, State[]> AllowedTransitions = new()
        {
            { State.Unknown, new[] { State.PreAnalysisForm, State.SmallTalk, State.HelpImproveFinancials } },
            { State.PreAnalysisForm, new[] { State.ExpectingForm } },
            { State.ExpectingForm, new[] { State.ExpectingFinancials, State.Exit } },
            { State.ExpectingFinancials, new[] { State.AnalyzeFinancials, State.Exit } },
            { State.AnalyzeFinancials, new[] { State.HelpImproveFinancials, State.ExpectingBusinessPlan, State.Exit } },
            { State.ExpectingBusinessPlan, new[] { State.ExpectingBusinessPlan, State.WriteEnisaReport, State.Exit } },
            { State.WriteEnisaReport, new[] { State.SmallTalk, State.Unknown, State.Exit } },
            { State.SmallTalk, new[] { State.SmallTalk, State.Unknown, State.HelpImproveFinancials } },
            { State.HelpImproveFinancials, new[] { State.ExpectingFinancials, State.SmallTalk, State.Exit } }
        };
        //public static async Task Main(string[] args)
        //{
        //    State state = State.EnisaReport;
        //    var messagesList = new List<Message>
        //    {
        //        new Message { role = "system", content = "Eres un analista financiero y un experto en préstamos ENISA (España)." },
        //        new Message { role = "system", content = "Tu objetivo es maximizar las posibilidades de que el usuario obtenga la aprobación de su préstamo." },
        //        new Message { role = "system", content = "No inventarás nada, sino que basarás tus respuestas en la información y documentos que proporcione el usuario." },
        //        new Message { role = "system", content = "Tu tono debe ser claro y formal." }
        //    };

        //}
        public static async Task Main(string[] args)
        {
            State state = State.Unknown;
            var messagesList = new List<Message>
            {
                new Message { role = "system", content = "Eres un analista financiero y un experto en préstamos ENISA (España)." },
                new Message { role = "system", content = "Tu objetivo es maximizar las posibilidades de que el usuario obtenga la aprobación de su préstamo." },
                new Message { role = "system", content = "No inventarás nada, sino que basarás tus respuestas en la información y documentos que proporcione el usuario." },
                new Message { role = "system", content = "Tu tono debe ser claro y formal." }
            };

            var stateHandlers = InitializeStateHandler(messagesList, newState => state = newState);

            Console.WriteLine("Inicia la conversación. Escribe END para salir.");
            string? input = "";
            string? chatbotResponse = "";
            while (!string.Equals(input, "END", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Tú: ");
                input = Console.ReadLine();
                if (input == "END") break;

                while (string.IsNullOrWhiteSpace(input))
                {
                    input = Console.ReadLine();
                }
                if (apiKey == null)
                    throw new ArgumentNullException("apiKey");
                if (state == State.Unknown || state == State.SmallTalk || state == State.HelpImproveFinancials || state == State.AnalyzeFinancials)
                {
                    var suggestedState = await StateRecognizer.Recognizer(input, apiKey, messagesList);

                    if (AllowedTransitions.TryGetValue(state, out var validNextStates) &&
                        validNextStates.Contains(suggestedState))
                    {
                        state = suggestedState;
                    }
                    else
                    {
                        // fallback si GPT se equivoca
                        state = State.Unknown;
                    }
                }
                if (state == State.Exit)
                {
                    Console.WriteLine("Conversación terminada. ¡Hasta pronto!");
                    break;
                }
                else if (stateHandlers.TryGetValue(state, out var handler))
                {
                    chatbotResponse = await handler(input);
                }
                else
                {
                    chatbotResponse = "Disculpa, no te he entendido.";
                }

                Console.WriteLine($"$Chatbot: {chatbotResponse}");
                Console.WriteLine(state);
                if (!string.IsNullOrEmpty(chatbotResponse))
                {
                    messagesList.Add(new Message { role = "assistant", content = chatbotResponse });
                    messagesList.Add(new Message { role = "system", content = $"Current State: {state}" });
                }
            }
        }

        public static async Task<String> SendGpt(string input, string apiKey, List<Message> messagesList)
        {
            if (apiKey == null)
                throw new NullReferenceException("An api key could not be found.");
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
            messagesList.Add(new Message { role = "user", content = input ?? "" });
            var requestBody = new
            {
                model = "gpt-5",
                messages = messagesList
            };

            string json = JsonSerializer.Serialize(requestBody);
            var response = await client.PostAsync(
                "https://api.openai.com/v1/chat/completions",
                new StringContent(json, Encoding.UTF8, "application/json")
            );
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error: {response.StatusCode}");
                Console.WriteLine(await response.Content.ReadAsStringAsync());
            }
            string result = await response.Content.ReadAsStringAsync();
            using var document = JsonDocument.Parse(result);

            var content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();
            return content ?? "";
        }
        public static double GetFinancialScore(string path)
        {
            if (!Path.Exists(path))
                throw new NullReferenceException("No se ha encontrado la ruta al excel.");
            EstadosFinancieros eeff = new EstadosFinancieros();
            eeff = ExcelReader.ReadExcelSheet(path, 2023, 2024);

            // calculamos formulas
            Calculos calc = ExcelReader.CalculateFormulas(eeff, 2023, 2024);

            //calculamos ratios financieros y economicos
            Ratios ratios = ExcelReader.CalculateRatios(calc, 2023, 2024);

            Scores scores = ExcelReader.GetScores(ratios);

            double numericScore = GiveRating.AddTotalScore(scores);
            return numericScore;
        }

        public static Dictionary<State, Func<string, Task<string>>> InitializeStateHandler(
             List<Message> messagesList,
             Action<State> updateState)
        {

            return new Dictionary<State, Func<string, Task<string>>>
            {
                { State.PreAnalysisForm, (input) => {
                    updateState(State.ExpectingForm);
                    return Task.FromResult("Por favor, completa el formulario de Preanálisis y envíame la ruta a tu archivo Excel en el siguiente mensaje.");
                }},

                { State.ExpectingForm, (input) => {
                    if (!File.Exists(input))
                        return Task.FromResult("No se ha encontrado el fichero, vuelva a escribir la ruta.");

                    PreAnalysisData data = PreAnalysisFormReader.ReadExcel(input);
                    var kvp = PreAnalysisFormReader.isFormAccepted(data);

                    if (!kvp.Key)
                    {
                        updateState(State.Exit);
                        return Task.FromResult("Disculpa, no puedes ser considerado para un préstamo:\n" + kvp.Value);
                    }
                    else
                    {
                        updateState(State.ExpectingFinancials);
                        return Task.FromResult("Genial! Tus respuestas están acorde con lo que busca ENISA. Por favor envia la ruta a tu MODELO 200.");
                    }
                }},

                { State.ExpectingFinancials, (input) => {
                    if (!File.Exists(input))
                        return Task.FromResult("No se ha encontrado el fichero, vuelva a escribir la ruta.");

                    updateState(State.AnalyzeFinancials);
                    double numericScore = GetFinancialScore(input);
                    string finalScore = GiveRating.GetFinalRating(numericScore);
                    bool isAccepted = GiveRating.isAccepted(numericScore);

                    return Task.FromResult(isAccepted
                    ? ($"Enhorabuena, tus estados financieros están en orden y has obtenido una calificación {finalScore}." +
                    Environment.NewLine +
                    "El siguiente paso para conseguir tu préstamo es redactar una memoria explicando tu modelo de negocio y " +
                    "las fortalezas de tu empresa en el mercado, para garantizar que ENISA te considere viable." +
                    "¿Quieres que te ayude con ese siguiente paso? (Sí/No)")
                    : "Lo siento, tus estados financieros no son adecuados para un préstamo. Podemos revisarlos juntos para ver qué se puede mejorar.");
                }},
                 { State.ExpectingBusinessPlan, (input) => {
                    if (!File.Exists(input))
                        return Task.FromResult("Por favor, proporciona la ruta a tu Business Plan (archivo PDF o Word).");
                    // Guardamos el path válido
                    lastBusinessPlanPath = input;
                    updateState(State.WriteEnisaReport);
                    return Task.FromResult("He recibido tu Business Plan. Ahora procederé a generar la memoria ENISA.");
                }},
                 { State.WriteEnisaReport, async (input) => {
                    if (string.IsNullOrWhiteSpace(lastBusinessPlanPath))
                        return "No tengo guardada la ruta al Business Plan. Por favor, vuelve a proporcionarla.";

                    string? path = Path.GetDirectoryName(Path.GetFullPath(lastBusinessPlanPath));
                    if (path == null)
                        throw new InvalidOperationException("No se pudo obtener la ruta del archivo.");
                    if (apiKey == null)
                        throw new InvalidOperationException("La API Key no puede ser null.");

                    await EnisaReportGenerator.GenerateReportAsync(apiKey, lastBusinessPlanPath, path);

                    return "La Memoria ENISA ha sido generada correctamente en el archivo 'EnisaReport.docx'.";
                }},
                { State.AnalyzeFinancials, async (input) => {
                    if(apiKey == null)
                        throw new NullReferenceException();
                    return await SendGpt(input, apiKey, messagesList);
                }},
                { State.SmallTalk, async (input) => {
                    if(apiKey == null)
                        throw new NullReferenceException();
                    return await SendGpt(input, apiKey, messagesList);
                }},
                { State.Unknown, async (input) =>{
                    if(apiKey == null)
                        throw new NullReferenceException();
                    return await SendGpt(input, apiKey, messagesList);
                }}
            };
        }


    }
}
