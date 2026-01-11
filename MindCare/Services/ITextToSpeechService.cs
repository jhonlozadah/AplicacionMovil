using System.Threading.Tasks;

namespace MindCare.Services
{
    public interface ITextToSpeechService
    {
        Task SpeakAsync(string text);
        void Speak(string text);
        void Stop();
    }
}
