using MindCare.Models;
using MindCare.Services;
using System;
using System.IO;
using System.Threading;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace MindCare.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class StoryPage : ContentPage
    {
        private string username;
        public StoryPage(string historia, ImageSource imagen, string username)
        {
            InitializeComponent();
            this.username = username;
            BindingContext = new StoryViewModel
            {
                Historia = historia,
                Imagen = imagen
            };
        }

        private async void OnGuardarClicked(object sender, EventArgs e)
        {
            var boton = sender as Button;
            if (boton == null)
                return;

            boton.IsEnabled = false;

            try
            {
                if (BindingContext is StoryViewModel vm && vm.Imagen is StreamImageSource imgSrc)
                {
                    Stream stream = await imgSrc.Stream(CancellationToken.None);
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        byte[] imagenBytes = memoryStream.ToArray();

                        var historia = new HistoriaGenerada
                        {
                            Usuario = username,
                            Texto = vm.Historia,
                            Imagen = imagenBytes,
                            FechaCreacion = DateTime.Now.ToString("g")
                        };

                        await HistoriaDatabase.GuardarHistoria(historia);
                        await DisplayAlert("Éxito", "Historia guardada correctamente.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
            }
            finally
            {
                Device.StartTimer(TimeSpan.FromSeconds(10),() =>
                {
                    boton.IsEnabled = true;
                    return false;
                });
            }
        }

        private async void OnBackClicked(object sender, System.EventArgs e)
        {
            await Navigation.PushAsync(new IndexPage(username));
        }

        public class StoryViewModel
        {
            public string Historia { get; set; }
            public ImageSource Imagen { get; set; }
        }
    }
}
