using MindCare.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;

namespace MindCare.Views
{
    public partial class RegisterPage : ContentPage
    {
        private bool consultaExitosa = false;
        private string _capturedFaceToken = null;

        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void OnConsultarDniClicked(object sender, EventArgs e)
        {
            string dni = dniEntry.Text?.Trim();

            if (string.IsNullOrWhiteSpace(dni) || dni.Length != 8)
            {
                await DisplayAlert("Error", "Ingrese un DNI válido de 8 dígitos.", "OK");
                consultaExitosa = false;
                return;
            }

            try
            {
                string token = "apis-token-12824.HUAGGkHXJjln9Sdw3h8p8Nh9DHrKFe2N";
                string url = $"https://api.apis.net.pe/v2/reniec/dni?numero={dni}";

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Add("Authorization", $"Bearer {token}");
                    client.DefaultRequestHeaders.Add("Referer", "https://apis.net.pe/consulta-dni-api");

                    var response = await client.GetAsync(url);

                    if (!response.IsSuccessStatusCode)
                    {
                        await DisplayAlert("Error", "No se pudo consultar el DNI. Verifica que sea correcto.", "OK");
                        consultaExitosa = false;
                        return;
                    }

                    var content = await response.Content.ReadAsStringAsync();
                    var data = JObject.Parse(content);

                    string nombres = data["nombres"]?.ToString();
                    string apellidoPaterno = data["apellidoPaterno"]?.ToString();
                    string apellidoMaterno = data["apellidoMaterno"]?.ToString();

                    if (!string.IsNullOrEmpty(nombres) && !string.IsNullOrEmpty(apellidoPaterno))
                    {
                        firstNameEntry.Text = nombres;
                        lastNameEntry.Text = $"{apellidoPaterno} {apellidoMaterno}";
                        consultaExitosa = true;
                    }
                    else
                    {
                        await DisplayAlert("Error", "No se encontraron datos para el DNI ingresado.", "OK");
                        consultaExitosa = false;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Error al consultar el DNI: {ex.Message}", "OK");
                consultaExitosa = false;
            }
        }

        private async Task OnCapturarFotoClicked()
        {
            try
            {
                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo == null)
                {
                    await DisplayAlert("Error", "No se capturó ninguna foto.", "OK");
                    return;
                }

                previewImage.Source = ImageSource.FromStream(() => photo.OpenReadAsync().Result);

                using (var stream = await photo.OpenReadAsync())
                using (var client = new HttpClient())
                using (var content = new MultipartFormDataContent())
                {
                    var apiKey = "RTZcH0VbBpzCCQpgG_L09B-rctIAeeYL";
                    var apiSecret = "NihRGOg62ar3sXspeT7J4QedrwVUUJbZ";

                    var imageContent = new StreamContent(stream);
                    imageContent.Headers.ContentDisposition = new System.Net.Http.Headers.ContentDispositionHeaderValue("form-data")
                    {
                        Name = "\"image_file\"",
                        FileName = "\"foto.jpg\""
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
                        _capturedFaceToken = json["faces"][0]?["face_token"]?.ToString();
                        await DisplayAlert("Éxito", "✅ Rostro capturado correctamente.", "OK");
                    }
                    else
                    {
                        await DisplayAlert("Error", "❌ No se detectó ningún rostro. Intenta con buena iluminación, rostro centrado y sin obstrucciones.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Ocurrió un error al capturar la imagen: {ex.Message}", "OK");
            }
        }

        private async void CapturarFoto_Clicked(object sender, EventArgs e)
        {
            await OnCapturarFotoClicked();
        }

        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            if (!consultaExitosa)
            {
                await DisplayAlert("Error", "Debe consultar y validar su DNI antes de registrarse.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(firstNameEntry.Text) ||
                string.IsNullOrWhiteSpace(lastNameEntry.Text) ||
                string.IsNullOrWhiteSpace(emailEntry.Text) ||
                string.IsNullOrWhiteSpace(usernameEntry.Text) ||
                string.IsNullOrWhiteSpace(passwordEntry.Text) ||
                string.IsNullOrWhiteSpace(repeatPasswordEntry.Text))
            {
                await DisplayAlert("Error", "Todos los campos son obligatorios.", "OK");
                return;
            }

            if (passwordEntry.Text != repeatPasswordEntry.Text)
            {
                await DisplayAlert("Error", "Las contraseñas no coinciden.", "OK");
                return;
            }

            if (passwordEntry.Text.Length < 8)
            {
                await DisplayAlert("Error", "La contraseña debe tener al menos 8 caracteres.", "OK");
                return;
            }

            if (string.IsNullOrEmpty(_capturedFaceToken))
            {
                await DisplayAlert("Error", "Debe capturar una foto antes de registrarse.", "OK");
                return;
            }

            var newUser = new User
            {
                FirstName = firstNameEntry.Text,
                LastName = lastNameEntry.Text,
                Email = emailEntry.Text,
                Username = usernameEntry.Text,
                Password = passwordEntry.Text,
                FaceToken = _capturedFaceToken
            };

            await App.Database.SaveUserAsync(newUser);
            await DisplayAlert("Éxito", "Usuario registrado con éxito.", "OK");
            await Navigation.PopAsync();
        }
    }
}