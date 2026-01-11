using MindCare.Services;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace MindCare.ViewModels
{
    public class ChatAvatarViewModel : BaseViewModel
    {
        private readonly ISpeechToTextService _speechService;
        private readonly ITextToSpeechService _ttsService;
        private readonly HttpClient _httpClient;
        private string _username;

        public ICommand StartRecordingCommand { get; }
        public ICommand StopRecordingCommand { get; }

        public ChatAvatarViewModel(string username)
        {
            _username = username;

            _speechService = DependencyService.Get<ISpeechToTextService>();
            _ttsService = DependencyService.Get<ITextToSpeechService>();
            _httpClient = new HttpClient();

            StartRecordingCommand = new Command(StartListening);
            StopRecordingCommand = new Command(StopListening);

            if (_speechService != null)
                _speechService.OnFinalResult += async (text) => await ProcessUserSpeech(text);
        }

        private void StartListening()
        {
            try
            {
                _speechService?.StartListening();
                System.Diagnostics.Debug.WriteLine("Iniciado StartListening()");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en StartListening: {ex.Message}");
                Device.BeginInvokeOnMainThread(async () =>
                    await Application.Current.MainPage.DisplayAlert("Micrófono", $"Error al iniciar escucha: {ex.Message}", "OK"));
            }
        }

        private void StopListening()
        {
            try
            {
                _speechService?.StopListening();
                System.Diagnostics.Debug.WriteLine("StopListening() ejecutado");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en StopListening: {ex.Message}");
                Device.BeginInvokeOnMainThread(async () =>
                    await Application.Current.MainPage.DisplayAlert("Micrófono", $"Error al detener escucha: {ex.Message}", "OK"));
            }
        }

        private async Task ProcessUserSpeech(string userText)
        {
            System.Diagnostics.Debug.WriteLine($"Texto reconocido: '{userText}'");

            if (string.IsNullOrWhiteSpace(userText))
            {
                Device.BeginInvokeOnMainThread(async () =>
                    await Application.Current.MainPage.DisplayAlert("Micrófono", "No se detectó voz. Intenta de nuevo.", "OK"));
                return;
            }

            try
            {
                string botResponse = await GetResponseFromOpenRouter(userText);
                System.Diagnostics.Debug.WriteLine($"Respuesta del bot: '{botResponse}'");

                if (_ttsService != null)
                    await _ttsService.SpeakAsync(botResponse);
                else
                    System.Diagnostics.Debug.WriteLine("ITextToSpeechService es null");
            }
            catch (HttpRequestException httpEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error HTTP: {httpEx.Message}");
                Device.BeginInvokeOnMainThread(async () =>
                    await Application.Current.MainPage.DisplayAlert("API Error", $"Error en la conexión con OpenRouter: {httpEx.Message}", "OK"));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error general: {ex.Message}");
                Device.BeginInvokeOnMainThread(async () =>
                    await Application.Current.MainPage.DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK"));
            }
        }

        public void StopSpeaking()
        {
            if (_ttsService != null)
            {
                DependencyService.Get<ITextToSpeechService>()?.Stop();
            }
        }
        private bool EsRelacionadoASaludMental(string input)
        {
            string lower = input.ToLower();

            string[] patrones = new[]
            {
        @"me siento (mal|triste|solo|deprimido|vacío|ansioso|estresado|culpable|cansado|feliz|sorprendido)",
        @"no tengo ganas",
        @"últimamente.*(mal|diferente|triste|raro|desmotivado|cansado|molesto|motivado|solo)",
        @"no estoy bien",
        @"estoy (decaído|sin ánimo|agotado|estresado|ansioso)",
        @"quiero hablar con alguien",
        @"me afecta.*emocional",
        @"cómo manejar (el|la) (estrés|ansiedad|tristeza|enojo)",
        @"me siento.*emocional",
        @"estoy pasando por un momento difícil",
        @"no encuentro motivación",
        @"estoy perdiendo el control",
        @"me cuesta dormir",
        @"me siento vacío",
        @"me siento confundido",
        @"hola", @"buenos días", @"buenas tardes", @"buenas noches", @"saludos"
    };

            string[] palabrasClave = new[]
            {
        "ansiedad", "estrés", "autoestima", "salud mental", "emociones", "tristeza", "felicidad",
        "depresión", "bienestar", "terapia", "psicólogo", "emocional", "preocupado", "duelo",
        "angustia", "culpa", "confianza", "miedo", "soledad", "ira", "relajación", "mindfulness",
        "hola", "saludos", "buenos días", "buenas tardes", "buenas noches"
    };

            return patrones.Any(p => System.Text.RegularExpressions.Regex.IsMatch(lower, p)) ||
                   palabrasClave.Any(p => lower.Contains(p));
        }

        private async Task<string> GetResponseFromOpenRouter(string prompt)
        {
            if (!EsRelacionadoASaludMental(prompt))
            {
                return "Solo puedo ayudarte con temas relacionados a salud mental y a las emociones. Por favor, reformula tu pregunta y vuelve a intentarlo.";
            }

            string apiKey = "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";
            string url = "https://openrouter.ai/api/v1/chat/completions";

            try
            {
                var requestData = new
                {
                    model = "mistralai/mistral-7b-instruct",
                    messages = new[]
                    {
                new { role = "system", content = "Eres un asistente amigable especializado en salud mental y emociones, si te saludan, se amable. No respondas preguntas fuera de este ámbito." },
                new { role = "user", content = prompt }
            }
                };

                var content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var response = await _httpClient.PostAsync(url, content);
                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"OpenRouter API Error {response.StatusCode}: {json}");
                    return $"Error al consultar OpenRouter: {response.StatusCode}";
                }

                var obj = JObject.Parse(json);
                string result = obj["choices"]?[0]?["message"]?["content"]?.ToString();
                if (string.IsNullOrEmpty(result))
                {
                    System.Diagnostics.Debug.WriteLine("Respuesta vacía de OpenRouter");
                    return "Lo siento, no entendí tu pregunta.";
                }

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Excepción al llamar OpenRouter: {ex.Message}");
                return "Ocurrió un error al procesar tu solicitud.";
            }
        }

    }
}
