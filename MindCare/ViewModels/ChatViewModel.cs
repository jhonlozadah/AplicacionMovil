using MindCare.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace MindCare.ViewModels
{
    public class ChatViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ChatMessage> ChatMessages { get; set; } = new ObservableCollection<ChatMessage>();

        private string _userInput;
        public string UserInput
        {
            get => _userInput;
            set
            {
                _userInput = value;
                OnPropertyChanged(nameof(UserInput));
                ((Command)SendCommand).ChangeCanExecute();
            }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged(nameof(IsBusy));
                ((Command)SendCommand).ChangeCanExecute();
            }
        }

        private int _intentosRestantes = 30;
        public int IntentosRestantes
        {
            get => _intentosRestantes;
            set
            {
                _intentosRestantes = value;
                OnPropertyChanged(nameof(IntentosRestantes));
                ((Command)SendCommand).ChangeCanExecute();
            }
        }

        public ICommand SendCommand { get; }
        private readonly string username;

        public ChatViewModel(string username)
        {
            this.username = username;
            SendCommand = new Command(async () => await SendMessageAsync(), CanSend);

            _ = LoadMessagesAsync();
        }

        private bool CanSend() =>
            !string.IsNullOrWhiteSpace(UserInput) && !IsBusy && IntentosRestantes > 0;

        private async Task LoadMessagesAsync()
        {
            var savedMessages = await App.ChatDB.GetMessagesByUserAsync(username);
            foreach (var msg in savedMessages)
            {
                ChatMessages.Add(msg);
            }

            await LoadOrResetUserStatsAsync();
        }

        private async Task LoadOrResetUserStatsAsync()
        {
            var stats = await App.ChatDB.GetStatsByUserAsync(username);

            if (stats == null)
            {
                stats = new UserChatStats
                {
                    Username = username,
                    UsedAttempts = 0,
                    LastReset = DateTime.Now
                };

                await App.ChatDB.SaveStatsAsync(stats); 
            }
            else
            {
                if ((DateTime.Now - stats.LastReset).TotalHours >= 24)
                {
                    stats.UsedAttempts = 0;
                    stats.LastReset = DateTime.Now;
                    await App.ChatDB.SaveStatsAsync(stats); 
                }
            }

            IntentosRestantes = 30 - stats.UsedAttempts;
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

        private async Task SendMessageAsync()
        {
            if (!CanSend()) return;

            IsBusy = true;

            var userMsg = new ChatMessage
            {
                Username = username,
                Message = UserInput,
                IsUser = true,
                Timestamp = DateTime.Now
            };

            ChatMessages.Add(userMsg);
            await App.ChatDB.SaveMessageAsync(userMsg);

            string input = UserInput;
            UserInput = string.Empty;

            var stats = await App.ChatDB.GetStatsByUserAsync(username);
            if (stats != null)
            {
                stats.UsedAttempts++;
                await App.ChatDB.SaveStatsAsync(stats);
                IntentosRestantes = 30 - stats.UsedAttempts;
            }

            if (!EsRelacionadoASaludMental(input))
            {
                await AddBotMessageAsync("Solo puedo ayudarte con temas relacionados a salud mental y a las emociones. Por favor, reformula tu pregunta y vuelve a intentarlo.");
                IsBusy = false;
                return;
            }

            try
            {
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(20) }) 
                {
                    var request = new HttpRequestMessage
                    {
                        Method = HttpMethod.Post,
                        RequestUri = new Uri("https://openrouter.ai/api/v1/chat/completions"),
                        Headers =
                {
                    { "Authorization", "Bearer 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" },
                    { "HTTP-Referer", "" },
                    { "X-Title", "MindCare" }
                },
                        Content = new StringContent(JsonConvert.SerializeObject(new
                        {
                            model = "mistralai/mistral-7b-instruct",
                            messages = new[]
                            {
                        new { role = "system", content = "Eres un asistente especializado únicamente en salud mental y emociones. Solo debes responder preguntas relacionadas con el bienestar emocional, el manejo del estrés, la ansiedad, la autoestima y temas afines. Si un usuario pregunta sobre otra temática, rechaza amablemente la solicitud indicando que no puedes ayudar con eso." },
                        new { role = "user", content = input }
                    },
                            temperature = 0.7
                        }), Encoding.UTF8, "application/json")
                    };

                    var response = await client.SendAsync(request);
                    var responseContent = await response.Content.ReadAsStringAsync();

                    if ((int)response.StatusCode == 429)
                    {
                        await AddBotMessageAsync("Has enviado demasiadas solicitudes. Por favor, espera un momento.");
                        return;
                    }

                    if (!response.IsSuccessStatusCode)
                    {
                        await AddBotMessageAsync($"Error {response.StatusCode}: {responseContent}");
                        return;
                    }

                    var json = JObject.Parse(responseContent);
                    var reply = json["choices"]?[0]?["message"]?["content"]?.ToString()?.Trim() ?? "No se recibió respuesta.";

                    await AddBotMessageAsync(reply);
                }
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                await AddBotMessageAsync("La solicitud tardó demasiado en responder. Por favor, intenta nuevamente en unos segundos.");
            }

            finally
            {
                await Task.Delay(500);
                IsBusy = false;

                if (IntentosRestantes == 0)
                {
                    await AddBotMessageAsync("Has alcanzado el límite de 30 mensajes.");
                }
            }
        }

        private async Task AddBotMessageAsync(string message)
        {
            var botMsg = new ChatMessage
            {
                Username = username,
                Message = message,
                IsUser = false,
                Timestamp = DateTime.Now
            };

            ChatMessages.Add(botMsg);
            await App.ChatDB.SaveMessageAsync(botMsg);
        }

        public async Task EliminarChatAsync()
        {
            await App.ChatDB.DeleteMessagesByUserAsync(username);
            ChatMessages.Clear();

            var stats = await App.ChatDB.GetStatsByUserAsync(username);
            if (stats != null)
            {
                IntentosRestantes = 30 - stats.UsedAttempts;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}