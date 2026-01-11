using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Xamarin.Forms;

namespace MindCare.Services
{
    public class BrevoEmailService
    {
        private const string ApiKey = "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";
        private const string ApiUrl = "https://api.brevo.com/v3/smtp/email";

        public static async Task<bool> SendVerificationEmailAsync(string toEmail, string toName, string code)
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("api-key", ApiKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var emailData = new
            {
                sender = new
                {
                    name = "Clave",
                    email = "lozadahuamanjhon@gmail.com"
                },
                to = new[]
     {
        new { email = toEmail, name = toName }
    },
                subject = "Código de verificación",
                htmlContent = $@"
        <div style='font-family: Arial, sans-serif; color: #333333; padding: 20px; background-color: #f9f9f9; border-radius: 8px;'>
            <h2 style='color: #1A0868;'>Hola {toName},</h2>
            <p>Hemos recibido una solicitud para recuperar tu contraseña en <strong>MindCare</strong>.</p>
            <p style='font-size: 16px;'>Tu código de verificación es:</p>
            <p style='font-size: 24px; font-weight: bold; color: #47E0C4;'>{code}</p>
            <hr style='margin: 20px 0;' />
            <p>Te recomendamos guardar tu contraseña en un lugar seguro o usar un gestor de contraseñas para evitar futuros inconvenientes.</p>
            <p>Si no solicitaste este código, puedes ignorar este mensaje.</p>
            <br />
            <p style='font-size: 13px; color: #888888;'>Este código expira en unos minutos por motivos de seguridad.</p>
        </div>"
            };


            var json = JsonConvert.SerializeObject(emailData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync(ApiUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                string error = await response.Content.ReadAsStringAsync();
                await Application.Current.MainPage.DisplayAlert("Error de Brevo", $"Status: {response.StatusCode}\n{error}", "OK");
            }

            return response.IsSuccessStatusCode;
        }
    }
}
