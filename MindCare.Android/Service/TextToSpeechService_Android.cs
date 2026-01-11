using Android.Speech.Tts;
using Xamarin.Forms;
using MindCare.Services;
using System.Threading.Tasks;

[assembly: Dependency(typeof(MindCare.Droid.Services.TextToSpeechService_Android))]
namespace MindCare.Droid.Services
{
    public class TextToSpeechService_Android : Java.Lang.Object, ITextToSpeechService, TextToSpeech.IOnInitListener
    {
        private TextToSpeech speaker;
        private string pendingText;
        private TaskCompletionSource<bool> tcsInit;

        public Task SpeakAsync(string text)
        {
            pendingText = text;

            if (speaker == null)
            {
                tcsInit = new TaskCompletionSource<bool>();
                speaker = new TextToSpeech(Android.App.Application.Context, this);
                return tcsInit.Task.ContinueWith(_ =>
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        speaker.Speak(pendingText, QueueMode.Flush, null, null);
                    });
                });
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    speaker.Speak(text, QueueMode.Flush, null, null);
                });
                return Task.CompletedTask;
            }
        }

        public void Speak(string text)
        {
            _ = SpeakAsync(text);
        }

        public void Stop()
        {
            if (speaker != null && speaker.IsSpeaking)
            {
                speaker.Stop();
            }
        }

        public void OnInit(OperationResult status)
        {
            if (status == OperationResult.Success)
            {
                var locale = new Java.Util.Locale("es", "ES");
                var result = speaker.SetLanguage(locale);

                if (result == LanguageAvailableResult.MissingData || result == LanguageAvailableResult.NotSupported)
                {
                    locale = new Java.Util.Locale("es"); 
                    speaker.SetLanguage(locale);
                    System.Diagnostics.Debug.WriteLine($"es-ES no disponible, usando {locale.Language}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Idioma establecido: {locale.Language}-{locale.Country}");
                }

                tcsInit?.TrySetResult(true);

                if (!string.IsNullOrEmpty(pendingText))
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        speaker.Speak(pendingText, QueueMode.Flush, null, null);
                    });
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"TTS no pudo inicializarse, status={status}");
            }
        }
    }
}
