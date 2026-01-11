using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MindCare.Services
{
    public class OpenAiService
    {
        private readonly string apiKey = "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";

        public async Task<string> GenerarHistoriaDesdeEmocion(string emocion)
        {
            try
            {
                var prompt = $"Crea una historia breve, creativa y positiva basada en la emoción '{emocion}'. Debe tener un estilo de fábula y dejar una enseñanza amable. Máximo 100 palabras.";

                var body = new
                {
                    model = "gpt-3.5-turbo",
                    messages = new[]
                    {
                        new { role = "system", content = "Eres un narrador empático que crea historias emocionales y reconfortantes." },
                        new { role = "user", content = prompt }
                    },
                    temperature = 0.8,
                    max_tokens = 250
                };

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                    var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);
                    var json = await response.Content.ReadAsStringAsync();

                    System.Diagnostics.Debug.WriteLine("🔍 JSON devuelto:\n" + json);

                    if (!response.IsSuccessStatusCode)
                        return $"❌ Error en la API: {response.StatusCode}\nMensaje: {json}";

                    var result = JsonConvert.DeserializeObject<OpenAiChatResponse>(json);

                    if (result?.choices == null || result.choices.Length == 0)
                        return "⚠️ La API respondió pero no devolvió ninguna historia.";

                    var historia = result.choices[0].message?.content;
                    if (string.IsNullOrWhiteSpace(historia))
                        return "⚠️ La historia generada está vacía.";

                    return historia.Trim();
                }
            }
            catch (Exception ex)
            {
                return $"⚠️ Excepción al generar historia: {ex.Message}";
            }
        }

        public async Task<string> GenerarImagenDesdeDescripcion(string descripcion)
        {
            try
            {
                var cleanDesc = descripcion.Replace("\n", " ").Replace("\"", "").Trim();
                if (cleanDesc.Length > 300)
                    cleanDesc = cleanDesc.Substring(0, 300);

                var prompt = $"Ilustración simple y emotiva basada en: {cleanDesc}";

                var body = new
                {
                    prompt = prompt,
                    n = 1,
                    size = "512x512"
                };

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                    var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");
                    var response = await client.PostAsync("https://api.openai.com/v1/images/generations", content);
                    var json = await response.Content.ReadAsStringAsync();

                    System.Diagnostics.Debug.WriteLine("🖼️ Respuesta de imagen:\n" + json);

                    if (!response.IsSuccessStatusCode)
                        return $"❌ Error al generar imagen: {response.StatusCode}\n{json}";

                    var result = JsonConvert.DeserializeObject<DalleImageResponse>(json);
                    if (result?.data == null || result.data.Length == 0 || string.IsNullOrWhiteSpace(result.data[0].url))
                        return "⚠️ La API no devolvió una imagen válida.";

                    return result.data[0].url;
                }
            }
            catch (Exception ex)
            {
                return $"⚠️ Excepción al generar imagen: {ex.Message}";
            }
        }
    }

    public class OpenAiChatResponse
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

    public class DalleImageResponse
    {
        public ImageData[] data { get; set; }

        public class ImageData
        {
            public string url { get; set; }
        }
    }
}
