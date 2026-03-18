using Microsoft.CognitiveServices.Speech;

namespace TRADUCTOR2.Services
{
    public class SpeechService
    {
        private readonly string apiKey = "API KEY";
        private readonly string region = "francecentral";

        public async Task<string> ReconocerVozAsync()
        {
            var config = SpeechConfig.FromSubscription(apiKey, region);
            config.SpeechRecognitionLanguage = "es-ES";

            using var recognizer = new SpeechRecognizer(config);

            var result = await recognizer.RecognizeOnceAsync();

            if (result.Reason == ResultReason.RecognizedSpeech)
            {
                return result.Text;
            }

            return string.Empty;
        }
    }
}