using MindCare.Services;
using MindCare.ViewModels;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace MindCare.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(usernameEntry.Text) || string.IsNullOrWhiteSpace(passwordEntry.Text))
            {
                await DisplayAlert("Error", "Debe ingresar su usuario y contraseña.", "OK");
                return;
            }

            if (passwordEntry.Text.Length < 8)
            {
                await DisplayAlert("Error", "La contraseña debe tener al menos 8 caracteres.", "OK");
                return;
            }

            var user = await App.Database.GetUserAsync(usernameEntry.Text, passwordEntry.Text);

            if (user == null)
            {
                await DisplayAlert("Error", "Usuario o contraseña incorrectos.", "OK");
                return;
            }

            await Navigation.PushAsync(new IndexPage(user.Username));
        }
        private async Task<bool> SolicitarPermisosAsync()
        {
            var statusCamera = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (statusCamera != PermissionStatus.Granted)
            {
                statusCamera = await Permissions.RequestAsync<Permissions.Camera>();
            }

            var statusStorage = await Permissions.CheckStatusAsync<Permissions.StorageRead>();
            if (statusStorage != PermissionStatus.Granted)
            {
                statusStorage = await Permissions.RequestAsync<Permissions.StorageRead>();
            }

            return statusCamera == PermissionStatus.Granted && statusStorage == PermissionStatus.Granted;
        }


        private async void OnVerificarRostroClicked(object sender, EventArgs e)
        {
            try
            {
                bool permisosOk = await SolicitarPermisosAsync();
                if (!permisosOk)
                {
                    await DisplayAlert("Permisos denegados", "Se requieren permisos de cámara y almacenamiento para continuar.", "OK");
                    return;
                }

                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo == null)
                {
                    await DisplayAlert("Error", "No se pudo tomar la foto.", "OK");
                    return;
                }

                await DisplayAlert("Info", "✅ Foto capturada correctamente", "OK");

                string faceTokenNuevo = "";

                using (Stream stream = await photo.OpenReadAsync())
                using (var client = new HttpClient())
                using (var content = new MultipartFormDataContent())
                {
                    var apiKey = "RTZcH0VbBpzCCQpgG_L09B-rctIAeeYL";
                    var apiSecret = "NihRGOg62ar3sXspeT7J4QedrwVUUJbZ";

                    var imageContent = new StreamContent(stream);
                    imageContent.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                    {
                        Name = "\"image_file\"",
                        FileName = "\"rostro.jpg\""
                    };
                    content.Add(imageContent);

                    var keyContent = new StringContent(apiKey);
                    keyContent.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                    {
                        Name = "\"api_key\""
                    };
                    content.Add(keyContent);

                    var secretContent = new StringContent(apiSecret);
                    secretContent.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                    {
                        Name = "\"api_secret\""
                    };
                    content.Add(secretContent);

                    var response = await client.PostAsync("https://api-us.faceplusplus.com/facepp/v3/detect", content);
                    var result = await response.Content.ReadAsStringAsync();

                    var json = JObject.Parse(result);
                    if (json["faces"]?.HasValues == true)
                    {
                        faceTokenNuevo = json["faces"][0]?["face_token"]?.ToString();
                    }
                    else
                    {
                        await DisplayAlert("Error", "❌ No se detectó ningún rostro. Intenta con buena iluminación, rostro centrado y sin obstrucciones.", "OK");
                        return;
                    }
                }

                var usuarios = await App.Database.GetAllUsersAsync();
                int intentos = 0;

                foreach (var user in usuarios)
                {
                    if (string.IsNullOrEmpty(user.FaceToken)) continue;

                    var compareContent = new FormUrlEncodedContent(new[]
                    {
                         new KeyValuePair<string, string>("api_key", "RTZcH0VbBpzCCQpgG_L09B-rctIAeeYL"),
                         new KeyValuePair<string, string>("api_secret", "NihRGOg62ar3sXspeT7J4QedrwVUUJbZ"),
                         new KeyValuePair<string, string>("face_token1", user.FaceToken),
                         new KeyValuePair<string, string>("face_token2", faceTokenNuevo)
                    });

                    using (HttpClient compareClient = new HttpClient())
                    {
                        var compareResp = await compareClient.PostAsync("https://api-us.faceplusplus.com/facepp/v3/compare", compareContent);
                        var compareResult = await compareResp.Content.ReadAsStringAsync();

                        var compareJson = JObject.Parse(compareResult);
                        double confidence = (double?)compareJson["confidence"] ?? 0;

                        if (confidence > 65)
                        {
                            await DisplayAlert("Bienvenido", $"✅ Rostro reconocido: {user.Username}", "Continuar");
                            await Navigation.PushAsync(new IndexPage(user.Username));
                            return;
                        }
                    }
                    intentos++;
                }

                await DisplayAlert("Error", $"❌ No se encontró coincidencia. Intentos realizados: {intentos}", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"⚠️ Ocurrió un error: {ex.Message}", "OK");
            }
        }

        private void OnTogglePasswordVisibilityClicked(object sender, EventArgs e)
        {
            passwordEntry.IsPassword = !passwordEntry.IsPassword;
            togglePasswordButton.Source = passwordEntry.IsPassword ? "ojo_tachado.png" : "ojoabierto.png";
        }

        private async void OnRegisterTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }

        private async void OnForgotPasswordTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RecoverPasswordPage());
        }
    }
}
