using FinancialChatBot.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FinancialChatBot.Servicios
{
    public enum State
    {
        Exit,
        PreAnalysisForm,
        ExpectingForm,
        ExpectingFinancials,
        AnalyzeFinancials,
        HelpImproveFinancials,
        EnisaReport,
        SmallTalk,
        Unknown,
        Error
    }
    public static class StateRecognizer
    {
        public static async Task<State> Recognizer(string input, string apiKey, List<Message> pastMessagesList)
        {
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                var messagesList = new List<Message>
            {
                new Message{ role = "system", content = "You are an expert in ENISA's loans and finance in general." },
                new Message{ role = "system", content = "Your goal is to help determine the state of the interaction, which is determined mostly by the user's intent with their message, to give the most accurate and natural response possible." },
                new Message{ role = "system", content = "The intents from which you have to choose are the following: Exit, PreAnalysisForm, ExpectingForm, ExpectingFinancials, AnalyzeFinancials, SmallTalk, Unknown, HelpImproveFinancials." },
                new Message{ role = "system", content = "Always respond in a single word, which must be one of the intents provided, and absolutely nothing else." },
                new Message{ role = "system", content = "Do not repeat states PreAnalysisForm or AnalyzeFinancials if they already happened before." },
                new Message{ role = "system", content = "PreAnalysisForm happens at the beginning stages of the conversation. If the user asks for help making the petition for their loan, signal to move to PreAnalysisForm." },
                new Message{ role = "system", content = "If chatbot has already asked for the completed PreAnalysis form, immediatly move to the ExpectingForm state, and exactly the same for ExpectingFinancials.." },
                new Message{ role = "system", content = "If they say yes, the chatbot will ask for the path to the completed form, and if everything is okay, signal to move to AnalyzeFinancials." },
                new Message{ role = "system", content = "In AnalyzeFinancials, the chatbot will ask for the path to the Excel file and analyze it. If analysis is successful, signal to move to EnisaReport." },
                new Message{ role = "system", content = "In AnalyzeFinancials, the chatbot will ask for the path to the Excel file and analyze it. If analysis is NOT successful, signal to move to Exit." },
                new Message{ role = "user", content = input }
            };
                if (pastMessagesList != null && pastMessagesList.Count > 0)
                    messagesList.AddRange(pastMessagesList);
                string content = await OpenAiClient.SendRequest(apiKey, messagesList);

                if (Enum.TryParse<State>(content, true, out var parsedState))
                    return parsedState;
                else
                    return State.Unknown;
            }
        }
    }
}
