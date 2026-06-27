using Newtonsoft.Json;
using System.Configuration;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace StockMarket.Services
{
    public class GroqService
    {
        private readonly string _apiKey;

        public GroqService()
        {
            _apiKey = ConfigurationManager.AppSettings["GroqApiKey"];
        }

        public async Task<string> AskAsync(string symbol, string prompt)
        {
            if (string.IsNullOrWhiteSpace(_apiKey))
            {
                return "Gabim: Groq API key mungon në Web.config.";
            }

            var endpoint = "https://api.groq.com/openai/v1/chat/completions";

            var requestBody = new
            {
                model = "llama-3.1-8b-instant",
                temperature = 0.4,
                max_tokens = 300,
                messages = new object[]
                {
                    new
                    {
                        role = "system",
                        content = "Ti je një AI këshillues për një dashboard aksionesh. " +
                                  "Përgjigju në shqip, shkurt, qartë dhe praktikisht. " +
                                  "Mos jep garanci fitimi. " +
                                  "Përdor maksimumi 5 fjali."
                    },
                    new
                    {
                        role = "user",
                        content = "Kompania aktuale është " + symbol + ". " +
                                  "Pyetja e përdoruesit është: " + prompt
                    }
                }
            };

            var json = JsonConvert.SerializeObject(requestBody);

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _apiKey);

                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(endpoint, content);
                var responseText = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return "Gabim nga Groq API: " + response.StatusCode + " - " + responseText;
                }

                dynamic parsed = JsonConvert.DeserializeObject(responseText);

                try
                {
                    return parsed.choices[0].message.content.ToString();
                }
                catch
                {
                    return "Nuk u mor një përgjigje e vlefshme nga Groq.";
                }
            }
        }
    }
}