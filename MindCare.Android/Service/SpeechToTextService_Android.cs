using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Speech;
using MindCare.Services;
using System;
using Xamarin.Forms;

[assembly: Dependency(typeof(MindCare.Droid.Services.SpeechToTextService_Android))]
namespace MindCare.Droid.Services
{
    public class SpeechToTextService_Android : Java.Lang.Object, IRecognitionListener, ISpeechToTextService
    {
        private SpeechRecognizer speechRecognizer;
        private Intent recognizerIntent;
        private bool isListening = false;

        public event Action<string> OnFinalResult;

        public SpeechToTextService_Android()
        {
            InitRecognizer();
        }

        private void InitRecognizer()
        {
            speechRecognizer?.Destroy();
            speechRecognizer = SpeechRecognizer.CreateSpeechRecognizer(Android.App.Application.Context);
            speechRecognizer.SetRecognitionListener(this);

            recognizerIntent = new Intent(RecognizerIntent.ActionRecognizeSpeech);
            recognizerIntent.PutExtra(RecognizerIntent.ExtraLanguageModel, RecognizerIntent.LanguageModelFreeForm);
            recognizerIntent.PutExtra(RecognizerIntent.ExtraCallingPackage, Android.App.Application.Context.PackageName);
            recognizerIntent.PutExtra(RecognizerIntent.ExtraLanguage, "es-ES");
            recognizerIntent.PutExtra(RecognizerIntent.ExtraPartialResults, true);
            recognizerIntent.PutExtra(RecognizerIntent.ExtraMaxResults, 5);
        }

        public void StartListening()
        {
            try
            {
                if (!isListening)
                {
                    isListening = true;
                    speechRecognizer?.Cancel();
                    System.Threading.Tasks.Task.Delay(100).Wait();
                    speechRecognizer?.StartListening(recognizerIntent);
                    System.Diagnostics.Debug.WriteLine("SpeechToText: StartListening() iniciado");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SpeechToText Start Error: {ex.Message}");
            }
        }

        public void StopListening()
        {
            try
            {
                if (isListening)
                {
                    speechRecognizer?.StopListening();
                    isListening = false;
                    System.Diagnostics.Debug.WriteLine("SpeechToText: StopListening() ejecutado");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SpeechToText Stop Error: {ex.Message}");
            }
        }

        public void OnResults(Bundle results)
        {
            isListening = false;
            var matches = results.GetStringArrayList(SpeechRecognizer.ResultsRecognition);
            if (matches != null && matches.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"SpeechToText Final: {matches[0]}");
                OnFinalResult?.Invoke(matches[0]);
            }
        }

        public void OnPartialResults(Bundle partialResults)
        {
            var matches = partialResults.GetStringArrayList(SpeechRecognizer.ResultsRecognition);
            if (matches != null && matches.Count > 0)
            {
                System.Diagnostics.Debug.WriteLine($"SpeechToText Partial: {matches[0]}");
            }
        }

        public void OnError([GeneratedEnum] SpeechRecognizerError error)
        {
            System.Diagnostics.Debug.WriteLine($"SpeechToText Error: {error}");

            // Llamar a OnFinalResult con texto vacío si hay NoMatch o Client
            if (error == SpeechRecognizerError.NoMatch || error == SpeechRecognizerError.Client)
            {
                OnFinalResult?.Invoke(""); // Esto asegura que el ViewModel reciba algo
            }

            // Reinit solo para errores críticos
            if (error == SpeechRecognizerError.Server || error == SpeechRecognizerError.SpeechTimeout)
            {
                try
                {
                    speechRecognizer?.Cancel();
                    speechRecognizer?.Destroy();
                    speechRecognizer = SpeechRecognizer.CreateSpeechRecognizer(Android.App.Application.Context);
                    speechRecognizer.SetRecognitionListener(this);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"SpeechToText Reinit Error: {ex.Message}");
                }
            }
        }


        public void OnReadyForSpeech(Bundle @params) { }
        public void OnBeginningOfSpeech() { }
        public void OnRmsChanged(float rmsdB) { }
        public void OnBufferReceived(byte[] buffer) { }
        public void OnEndOfSpeech() { }
        public void OnEvent(int eventType, Bundle @params) { }
    }
}
