using Microsoft.CognitiveServices.Speech;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using TRADUCTOR2.Models;

namespace TRADUCTOR2.Services
{
    public class TextToSpeechService
    {
        private readonly string apiKey = "APY KEY";
        private readonly string region = "francecentral";

        public async Task HablarAsync(string texto, string voiceName)
        {
            var config = SpeechConfig.FromSubscription(apiKey, region);
            config.SpeechSynthesisVoiceName = voiceName;

            using var synthesizer = new SpeechSynthesizer(config);
            await synthesizer.SpeakTextAsync(texto);
        }

        public async Task<List<VozModel>> ObtenerVocesAsync()
        {
            using var client = new HttpClient();
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", apiKey);

            var response = await client.GetAsync($"https://{region}.tts.speech.microsoft.com/cognitiveservices/voices/list");
            var json = await response.Content.ReadAsStringAsync();

            var opcionesJson = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var voces = JsonSerializer.Deserialize<List<VozModel>>(json, opcionesJson);

            return voces ?? new List<VozModel>();
        }
    }
}
