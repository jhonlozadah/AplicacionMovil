using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Services
{
    public interface ISpeechToTextService
    {
        event Action<string> OnFinalResult;
        void StartListening();
        void StopListening();
    }
}
