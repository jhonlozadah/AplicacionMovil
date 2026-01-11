using MindCare.Views;
using Plugin.SimpleAudioPlayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Xamarin.Forms;

namespace MindCare.Services
{
    public static class AudioService
    {
        static ISimpleAudioPlayer fondoPlayer;
        static ISimpleAudioPlayer efectoPlayer;

        public static void PlayFondo()
        {
            if (fondoPlayer == null)
            {
                fondoPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
                fondoPlayer.Load(GetStreamFromFile("fondo"));
                fondoPlayer.Loop = true;
            }
            fondoPlayer.Play();
        }

        public static void StopFondo()
        {
            fondoPlayer?.Stop();
        }

        public static void PlayAcierto()
        {
            PlayEffect("acierto");
        }

        public static void PlayFallo()
        {
            PlayEffect("fallo");
        }

        private static void PlayEffect(string fileName)
        {
            efectoPlayer = CrossSimpleAudioPlayer.CreateSimpleAudioPlayer();
            efectoPlayer.Load(GetStreamFromFile(fileName));
            efectoPlayer.Play();
        }

        private static Stream GetStreamFromFile(string filename)
        {
            var loader = DependencyService.Get<IAudioLoader>();
            if (loader == null)
                throw new Exception("No se encontró la implementación de IAudioLoader para esta plataforma.");

            return loader.GetAudioStream(filename);
        }
    }
}
