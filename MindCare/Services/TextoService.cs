using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MindCare.Services
{
    public class TextoService
    {
        private readonly string openRouterKey = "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";

        public async Task<string> GenerarHistoriaDesdeEmocion(string emocion, string nombreUsuario)
        {
            var prompt = $"Crea una historia breve, entendible, divertida, positiva y emocional donde el protagonista sea una persona llamada {nombreUsuario}, y esté basada en la emoción '{emocion}'. " +
                         $"La historia debe tener estilo de fábula o cuento con una enseñanza amable. Máximo 100 palabras.";

            var body = new
            {
                model = "mistralai/mistral-7b-instruct",
                messages = new[]
                {
                    new { role = "system", content = "Eres un narrador sensible que crea historias breves, divertidas, entendibles, emocionales y esperanzadoras." },
                    new { role = "user", content = prompt }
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
                return data?.choices?[0]?.message?.content?.Trim() ?? "No se pudo generar historia.";
            }
        }
    }

    public class OpenRouterResponse
    {
        public Choice[] choices { get; set; }
        public class Choice
        {
            public Message message { get; set; }
        }
        public class Message
        {
            public string content { get; set; }
        }
    }
}
