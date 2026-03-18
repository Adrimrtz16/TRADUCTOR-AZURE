using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace TRADUCTOR2.Services
{
    public class TranslatorService
    {
        private readonly string apiKey = "API KEY";
        private readonly string region = "francecentral";
        private readonly string endpoint = "https://api.cognitive.microsofttranslator.com/";

        public async Task<string> TraducirAsync(string texto, string idiomaDestino = "en")
        {
            using var client = new HttpClient();

            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", apiKey);
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Region", region);

            var body = new object[] { new { Text = texto } };
            var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{endpoint}translate?api-version=3.0&to={idiomaDestino}", content);

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var traducido = doc.RootElement[0].GetProperty("translations")[0].GetProperty("text").GetString();

            return traducido ?? "";
        }

        public async Task<Dictionary<string, string>> ObtenerIdiomasAsync()
        {
            using var client = new HttpClient();

            var response = await client.GetAsync("https://api.cognitive.microsofttranslator.com/languages?api-version=3.0");

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);

            var idiomas = new Dictionary<string, string>();

            var translation = doc.RootElement.GetProperty("translation");

            foreach (var idioma in translation.EnumerateObject())
            {
                var codigo = idioma.Name;
                var nombre = idioma.Value.GetProperty("name").GetString();

                idiomas[codigo] = nombre;
            }

            return idiomas;
        }
    }
}