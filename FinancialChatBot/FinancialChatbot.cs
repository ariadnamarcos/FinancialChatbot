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
        private static readonly Dictionary<State, State[]> AllowedTransitions = new()
        {
            { State.Unknown, new[] { State.PreAnalysisForm, State.SmallTalk, State.HelpImproveFinancials } },
            { State.PreAnalysisForm, new[] { State.ExpectingForm } },
            { State.ExpectingForm, new[] { State.ExpectingFinancials, State.Exit } },
            { State.ExpectingFinancials, new[] { State.AnalyzeFinancials, State.Exit } },
            { State.AnalyzeFinancials, new[] { State.EnisaReport, State.Exit } },
            { State.EnisaReport, new[] { State.SmallTalk, State.HelpImproveFinancials, State.Exit } },
            { State.SmallTalk, new[] { State.SmallTalk, State.Unknown, State.HelpImproveFinancials } },
            { State.HelpImproveFinancials, new[] { State.ExpectingFinancials, State.SmallTalk, State.Exit } }
        };
        public static async Task Main(string[] args)
        {
            State state = State.Unknown;
            var messagesList = new List<Message>
                {
                    new Message { role = "system", content = "You are a financial analyst and an expert in ENISA loans (Spain)." },
                    new Message { role = "system", content = "Your objective is to maximize the possibilities for the user to get his/her loan approved." },
                    new Message { role = "system", content = "You will not invent anything, but rather base your responses on the information and documents that the user provides." },
                    new Message { role = "system", content = "Your tone must be clear and formal." }
                };
            var stateHandlers = InitializeStateHandler(messagesList, newState => state = newState);

            Console.WriteLine("Iniciate a conversation. Type 'END' to exit.");
            string? input = "";
            string? chatbotResponse = "";
            while (!string.Equals(input, "END", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("$You: ");
                input = Console.ReadLine();
                if (input == "END") break;

                while (string.IsNullOrWhiteSpace(input))
                {
                    input = Console.ReadLine();
                }
                if (apiKey == null)
                    throw new ArgumentNullException("apiKey");
                if (state == State.Unknown || state == State.SmallTalk || state == State.HelpImproveFinancials)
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
                    Console.WriteLine("Conversation finished. Goodbye!");
                    break;
                }
                else if (stateHandlers.TryGetValue(state, out var handler))
                {
                    chatbotResponse = await handler(input);
                }
                else
                {
                    chatbotResponse = "Sorry, I didn't understand.";
                }

                Console.WriteLine($"$Chatbot: {chatbotResponse}");

                if (!string.IsNullOrEmpty(chatbotResponse))
                {
                    messagesList.Add(new Message { role = "assistant", content = chatbotResponse });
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
                throw new NullReferenceException("Excel Path could not be found.");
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
                    return Task.FromResult("Please, fill out the PreAnalysisForm canvas and send the path to your Excel form in the next message.");
                }},

                { State.ExpectingForm, (input) => {
                    if (!File.Exists(input))
                        return Task.FromResult("The path specified does not exist. Please provide a valid one.");

                    PreAnalysisData data = PreAnalysisFormReader.ReadExcel(input);
                    var kvp = PreAnalysisFormReader.isFormAccepted(data);

                    if (!kvp.Key)
                    {
                        updateState(State.Exit);
                        return Task.FromResult("Sorry, you cannot be considered suitable for an ENISA loan:\n" + kvp.Value);
                    }
                    else
                    {
                        updateState(State.ExpectingFinancials);
                        return Task.FromResult("Great! Your responses match what ENISA is looking for! Please provide your financials file.");
                    }
                }},

                { State.ExpectingFinancials, (input) => {
                    if (!File.Exists(input))
                        return Task.FromResult("The file specified does not exist. Please provide another one.");

                    updateState(State.AnalyzeFinancials);
                    double numericScore = GetFinancialScore(input);
                    string finalScore = GiveRating.GetFinalRating(numericScore);
                    bool isAccepted = GiveRating.isAccepted(numericScore);

                    return Task.FromResult(isAccepted
                        ? ($"Congratulations, your financials are in order and you obtained a {finalScore} score." +
                        Environment.NewLine +
                        "The next step to you getting your loan is to write a report explaining your business model and " +
                        "your company's strength in the market to ensure that ENISA sees you as viable." +
                        "Would you like me to help you with that Next?")
                        : "Sorry, your financials make you unsuitable for a loan. We can go over them to see what can be improved.");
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
