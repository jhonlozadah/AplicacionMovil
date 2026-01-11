using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace MindCare.Views
{
    public interface IAudioLoader
    {
        Stream GetAudioStream(string filename);
    }
}
