using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace MindCare.Services
{
    public class StabilityImageService
    {
        private readonly string apiKey = "sk-PXHG9JalLbpKwghaOTMr0VkbvT76OQOw78wK7HcAn1Ul77Z7";

        public async Task<byte[]> GenerarImagenDesdeTexto(string prompt)
        {
            var endpoint = "https://api.stability.ai/v2beta/stable-image/generate/core";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("image/*"));

                var form = new MultipartFormDataContent();

                var promptContent = new StringContent(prompt);
                promptContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"prompt\""
                };
                form.Add(promptContent);

                var formatContent = new StringContent("png");
                formatContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"output_format\""
                };
                form.Add(formatContent);

                var modelContent = new StringContent("stable-diffusion-xl-beta-v2-2-2");
                modelContent.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data")
                {
                    Name = "\"model\""
                };
                form.Add(modelContent);

                var response = await client.PostAsync(endpoint, form);

                if (!response.IsSuccessStatusCode)
                {
                    var errorText = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"❌ Error Stability: {response.StatusCode}\n{errorText}");
                    return null;
                }

                var imageBytes = await response.Content.ReadAsByteArrayAsync();
                return imageBytes;
            }
        }
    }
}
