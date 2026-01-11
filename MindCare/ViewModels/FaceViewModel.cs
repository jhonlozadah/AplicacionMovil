using MindCare.Models;
using MindCare.Services;
using MindCare.Views;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace MindCare.ViewModels
{
    public class FaceViewModel : INotifyPropertyChanged
    {
        public ICommand SelectImageCommand { get; set; }
        public ICommand TakePhotoCommand { get; set; }

        private string _emotionResult;
        private string nombreUsuario;
        private ImageSource _selectedImage;

        public string EmotionResult
        {
            get => _emotionResult;
            set { _emotionResult = value; OnPropertyChanged(); }
        }

        public ImageSource SelectedImage
        {
            get => _selectedImage;
            set { _selectedImage = value; OnPropertyChanged(); }
        }

        private const string API_KEY = "6Tu6dp3Vy6LcRALXaQ5mMZIdzZKna_C6";
        private const string API_SECRET = "accWLe5G_ivSImn2x-oNvAwUXZZwcUaN";

        public FaceViewModel(string nombreUsuario)
        {
            SelectImageCommand = new Command(async () => await SelectAndAnalyzeImage());
            TakePhotoCommand = new Command(async () => await TakePhotoAndAnalyze());
            this.nombreUsuario = nombreUsuario;
        }

        private void ResetUI()
        {
            EmotionResult = string.Empty;
            SelectedImage = null;
        }

        private async Task SelectAndAnalyzeImage()
        {
            ResetUI();

            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Selecciona una imagen"
            });

            if (result == null)
                return;

            using (var stream = await result.OpenReadAsync())
            {
                var memoryStream = new MemoryStream();
                await stream.CopyToAsync(memoryStream);
                var imageBytes = memoryStream.ToArray();

                if (imageBytes.Length > 5 * 1024 * 1024)
                {
                    EmotionResult = "⚠️ La imagen es demasiado pesada (más de 5MB). Selecciona otra.";
                    return;
                }

                SelectedImage = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                await AnalyzeImage(imageBytes);
            }
        }

        private async Task TakePhotoAndAnalyze()
        {
            ResetUI();
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo == null)
                    return;

                using (var stream = await photo.OpenReadAsync())
                {
                    var memoryStream = new MemoryStream();
                    await stream.CopyToAsync(memoryStream);
                    var imageBytes = memoryStream.ToArray();

                    if (imageBytes.Length > 5 * 1024 * 1024)
                    {
                        EmotionResult = "⚠️ La imagen capturada es demasiado pesada (más de 5MB). Intenta otra.";
                        return;
                    }

                    SelectedImage = ImageSource.FromStream(() => new MemoryStream(imageBytes));
                    await AnalyzeImage(imageBytes);
                }
            }
            catch (Exception ex)
            {
                EmotionResult = $"Error al tomar la foto: {ex.Message}";
            }
        }

        private async Task AnalyzeImage(byte[] imageBytes)
        {
            try
            {
                EmotionResult = "Analizando imagen...";

                var content = new MultipartFormDataContent();

                var imageContent = new ByteArrayContent(imageBytes);
                imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                content.Add(new StringContent("emotion,age,gender"), "return_attributes");
                content.Add(imageContent, "image_file", "rostro.jpg");

                using (var httpClient = new HttpClient())
                {
                    var url = $"https://api-us.faceplusplus.com/facepp/v3/detect?api_key={API_KEY}&api_secret={API_SECRET}";

                    var response = await httpClient.PostAsync(url, content);
                    var json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        EmotionResult = $"Error API: {response.StatusCode}\nMensaje: {json}";
                        return;
                    }

                    var data = JsonConvert.DeserializeObject<FaceApiResponse>(json);
                    if (data?.faces?.Count > 0)
                    {
                        var emotions = data.faces[0].attributes.emotion;
                        var emocionesAjustadas = emotions.ToDictionary(e => e.Key, e => e.Value);

                        if (emocionesAjustadas["neutral"] > 60)
                            emocionesAjustadas["neutral"] -= 10;

                        if (emocionesAjustadas["sadness"] >= 15)
                            emocionesAjustadas["sadness"] += 8;
                        if (emocionesAjustadas["anger"] >= 15)
                            emocionesAjustadas["anger"] += 5;
                        if (emocionesAjustadas["surprise"] >= 15)
                            emocionesAjustadas["surprise"] += 3;

                        var emocionDominante = emocionesAjustadas
                            .OrderByDescending(e => e.Value)
                            .First();

                        string emocionTraducida; switch (emocionDominante.Key) { case "anger": emocionTraducida = "Enojo"; break; case "disgust": emocionTraducida = "Disgusto"; break; case "fear": emocionTraducida = "Miedo"; break; case "happiness": emocionTraducida = "Felicidad"; break; case "neutral": emocionTraducida = "Neutral"; break; case "sadness": emocionTraducida = "Tristeza"; break; case "surprise": emocionTraducida = "Sorpresa"; break; default: emocionTraducida = emocionDominante.Key; break; }

                        var edad = data.faces[0].attributes.age.value;
                        var genero = data.faces[0].attributes.gender.value == "Male" ? "Hombre" : "Mujer";

                        EmotionResult = $"Emoción: {emocionTraducida.ToUpper()} ({emocionDominante.Value:F1}%)\n" +
                                        $"Edad: {edad} años\n" +
                                        $"Género: {genero}";

                        var textoService = new TextoService();
                        var stabilityService = new StabilityImageService();
                        var historia = await textoService.GenerarHistoriaDesdeEmocion(emocionTraducida, nombreUsuario);
                        var traductor = new TraduccionService();
                        var historiaTraducida = await traductor.TraducirAlIngles(historia);

                        var imageBytesGenerated = await stabilityService.GenerarImagenDesdeTexto(historiaTraducida);

                        ImageSource imagen = null;
                        if (imageBytesGenerated != null && imageBytesGenerated.Length > 0)
                        {
                            imagen = ImageSource.FromStream(() => new MemoryStream(imageBytesGenerated));
                        }

                        await Application.Current.MainPage.Navigation.PushAsync(new StoryPage(historia, imagen, nombreUsuario));
                    }
                    else
                    {
                        EmotionResult = "No se detectó ningún rostro.";
                    }
                }
            }
            catch (Exception ex)
            {
                EmotionResult = $"Error: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "") =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
