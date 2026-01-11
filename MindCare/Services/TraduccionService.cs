using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MindCare.Services
{
    public class TraduccionService
    {
        private readonly string openRouterKey = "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";

        public async Task<string> TraducirAlIngles(string texto)
        {
            var body = new
            {
                model = "mistralai/mistral-7b-instruct",
                messages = new[]
                {
                new { role = "system", content = "You are a translation assistant. Translate everything to English only." },
                new { role = "user", content = $"Traduce esto al inglés: {texto}" }
            }
            };

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {openRouterKey}");
                client.DefaultRequestHeaders.Add("HTTP-Referer", "https://mindcare.com");
                client.DefaultRequestHeaders.Add("X-Title", "MindCare");

                var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://openrouter.ai/api/v1/chat/completions", content);
                var json = await response.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<OpenRouterResponse>(json);
                return data?.choices?[0]?.message?.content?.Trim() ?? "Translation failed.";
            }
        }
    }

}
