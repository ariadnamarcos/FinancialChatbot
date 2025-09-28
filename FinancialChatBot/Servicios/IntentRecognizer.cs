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
        ExpectingBusinessPlan,
        WriteEnisaReport,
        ExpectingForecastInputs,
        FinancialForecasts,
        SmallTalk,
        Unknown,
        Error,
        ExpectingNextSteps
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
                    new Message{ role = "system", content = "Eres un experto en los préstamos de ENISA y en finanzas en general." },
                    new Message{ role = "system", content = "Tu objetivo es ayudar a determinar el estado de la interacción, que se define principalmente por la intención del usuario en su mensaje, para dar la respuesta más precisa y natural posible." },
                    new Message{ role = "system", content = "Los estados entre los que debes elegir son los siguientes: Exit, PreAnalysisForm, ExpectingForm, ExpectingFinancials, AnalyzeFinancials, ExpectingBusinessPlan, WriteEnisaReport,SmallTalk, Unknown, HelpImproveFinancials, ExpectingNextSteps, ExpectingForecastInputs, FinancialForecasts." },
                    new Message{ role = "system", content = "Responde siempre con una sola palabra, que debe ser uno de los estados proporcionados, y absolutamente nada más." },
                    new Message{ role = "system", content = "No repitas los estados PreAnalysisForm o AnalyzeFinancials si ya han ocurrido antes." },
                    new Message{ role = "system", content = "PreAnalysisForm ocurre en las fases iniciales de la conversación. Si el usuario pide ayuda para preparar la petición de su préstamo, señala el paso a PreAnalysisForm." },
                    new Message{ role = "system", content = "Si el chatbot ya ha pedido el formulario de Preanálisis completado, pasa inmediatamente al estado ExpectingForm, y lo mismo exactamente para ExpectingFinancials." },
                    new Message{ role = "system", content = "Si el usuario dice que sí, el chatbot pedirá la ruta al formulario completado y, si todo está correcto, señalará el paso a AnalyzeFinancials." },
                    new Message{ role = "system", content = "En AnalyzeFinancials, el chatbot pedirá la ruta al archivo Excel y lo analizará. Si el análisis es exitoso y el usuario desea continuar, señalará el paso a ExpectBusinessPlan." },
                    new Message{ role = "system", content = "En AnalyzeFinancials, el chatbot pedirá la ruta al archivo Excel y lo analizará. Si el análisis NO es exitoso, el chatbot preguntará si queremos ayuda mejorando las finanzas. Si el usuario indica que sí, pasamos al estado HelpImproveFinancials. Si no, pasamos al estado ExpectingNextSteps." },
                    new Message{ role = "system", content = "En ExpectingBusinessPlan, si el path no es correcto, nos quedamos. En caso contrario, pasamos a WriteEnisaReport." },
                    new Message{ role = "system", content = "En WriteEnisaReport, si el usuario indica que quiere que le ayudemos con las proyecciones financieras, pasamos al estado ExpectingForecastInputs, en caso contrario, nos vamos a ExpectingNextSteps." },
                    new Message{ role = "system", content = "" },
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
