using MindCare.Droid;
using MindCare.Services;
using MindCare.Views;
using System;
using System.IO;
using Xamarin.Forms;
[assembly: Dependency(typeof(AudioLoader_Android))]


namespace MindCare.Droid
{
    public class AudioLoader_Android : IAudioLoader
    {
        public Stream GetAudioStream(string filename)
        {
            var context = Android.App.Application.Context;
            try
            {
                return context.Assets.Open($"{filename}.mp3");
            }
            catch (Exception ex)
            {
                throw new FileNotFoundException($"No se pudo cargar el archivo de audio: {filename}.mp3", ex);
            }
        }
    }
}