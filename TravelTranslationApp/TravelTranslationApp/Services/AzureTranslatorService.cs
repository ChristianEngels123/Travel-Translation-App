using Azure;
using Azure.AI.Translation.Text;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TravelTranslationApp.Services
{
    public class AzureTranslatorService : ITranslationService
    {
        private readonly TextTranslationClient _translationClient;
        private readonly IConfiguration _configuration;

        public AzureTranslatorService(IConfiguration configuration)
        {
            _configuration = configuration;
            
            // Initialize Azure Translator client
            string apiKey = configuration["AzureTranslator:ApiKey"];
            string endpoint = configuration["AzureTranslator:Endpoint"];

            // Correct way to initialize TextTranslationClient
            _translationClient = new TextTranslationClient(new AzureKeyCredential(apiKey), new Uri(endpoint));
        }

        public async Task<string> TranslateTextAsync(string text, string sourceLanguage, string targetLanguage)
        {
            try
            {
                Response<IReadOnlyList<TranslatedTextItem>> response = await _translationClient.TranslateAsync(
                    targetLanguage,
                    new[] { text },
                    sourceLanguage: sourceLanguage == "auto" ? null : sourceLanguage.ToLower());

                return response.Value.FirstOrDefault()?.Translations?.FirstOrDefault()?.Text ?? text;
            }
            catch (Exception ex)
            {
                throw new Exception($"Translation failed: {ex.Message}", ex);
            }
        }

        public async Task<List<string>> GetCountryLanguagesAsync(string countryCode)
        {
            // Country to official languages mapping
            var countryLanguages = new Dictionary<string, List<string>>
            {
                // North America
                { "US", new List<string> { "en" } },
                { "CA", new List<string> { "en", "fr" } },
                { "MX", new List<string> { "es" } },

                // South America
                { "AR", new List<string> { "es" } },
                { "BR", new List<string> { "pt" } },
                { "CL", new List<string> { "es" } },
                { "CO", new List<string> { "es" } },
                { "PE", new List<string> { "es" } },
                { "VE", new List<string> { "es" } },
                { "BO", new List<string> { "es" } },
                { "PY", new List<string> { "es" } },
                { "UY", new List<string> { "es" } },
                { "EC", new List<string> { "es" } },
                { "GY", new List<string> { "en" } },
                { "SR", new List<string> { "nl" } },
                { "GF", new List<string> { "fr" } },

                // Europe
                { "GB", new List<string> { "en" } },
                { "IE", new List<string> { "en" } },
                { "FR", new List<string> { "fr" } },
                { "DE", new List<string> { "de" } },
                { "IT", new List<string> { "it" } },
                { "ES", new List<string> { "es" } },
                { "PT", new List<string> { "pt" } },
                { "NL", new List<string> { "nl" } },
                { "BE", new List<string> { "nl", "fr", "de" } },
                { "AT", new List<string> { "de" } },
                { "CH", new List<string> { "de", "fr", "it" } },
                { "PL", new List<string> { "pl" } },
                { "CZ", new List<string> { "cs" } },
                { "SK", new List<string> { "sk" } },
                { "HU", new List<string> { "hu" } },
                { "RO", new List<string> { "ro" } },
                { "BG", new List<string> { "bg" } },
                { "GR", new List<string> { "el" } },
                { "SE", new List<string> { "sv" } },
                { "NO", new List<string> { "no" } },
                { "DK", new List<string> { "da" } },
                { "FI", new List<string> { "fi" } },
                { "RU", new List<string> { "ru" } },
                { "UA", new List<string> { "uk" } },
                { "BY", new List<string> { "be" } },

                // Asia
                { "CN", new List<string> { "zh-Hans" } },
                { "TW", new List<string> { "zh-Hant" } },
                { "HK", new List<string> { "zh-Hant", "en" } },
                { "JP", new List<string> { "ja" } },
                { "KR", new List<string> { "ko" } },
                { "IN", new List<string> { "hi", "en", "bn", "ta", "te", "mr", "gu", "kn", "ml" } },
                { "PK", new List<string> { "ur", "en" } },
                { "BD", new List<string> { "bn" } },
                { "TH", new List<string> { "th" } },
                { "VN", new List<string> { "vi" } },
                { "ID", new List<string> { "id" } },
                { "MY", new List<string> { "ms", "en" } },
                { "SG", new List<string> { "en", "zh-Hans", "ms", "ta" } },
                { "PH", new List<string> { "fil", "en" } },
                { "TL", new List<string> { "pt" } },

                // Middle East
                { "SA", new List<string> { "ar" } },
                { "AE", new List<string> { "ar", "en" } },
                { "IL", new List<string> { "he" } },
                { "IQ", new List<string> { "ar" } },
                { "TR", new List<string> { "tr" } },
                { "IR", new List<string> { "fa" } },

                // Africa
                { "EG", new List<string> { "ar" } },
                { "NG", new List<string> { "en" } },
                { "KE", new List<string> { "sw", "en" } },
                { "ZA", new List<string> { "af", "en", "zu", "xh" } },
                { "ET", new List<string> { "am" } },

                // Oceania
                { "AU", new List<string> { "en" } },
                { "NZ", new List<string> { "en" } }
            };

            if (countryLanguages.TryGetValue(countryCode.ToUpper(), out var languages))
            {
                return await Task.FromResult(languages);
            }

            return new List<string>();
        }

        public async Task<Dictionary<string, string>> TranslateToMultipleLanguagesAsync(string text, List<string> targetLanguages)
        {
            var results = new Dictionary<string, string>();

            foreach (var language in targetLanguages)
            {
                try
                {
                    var translated = await TranslateTextAsync(text, "auto", language);
                    results[language] = translated;
                }
                catch (Exception ex)
                {
                    results[language] = $"Error: {ex.Message}";
                }
            }

            return results;
        }

        public async Task<List<Language>> GetAvailableLanguagesAsync()
        {
            try
            {
                // Return a hardcoded list of supported languages for Azure Translator
                var languages = new List<Language>
                {
                    new Language { Code = "en", Name = "English" },
                    new Language { Code = "es", Name = "Spanish" },
                    new Language { Code = "fr", Name = "French" },
                    new Language { Code = "de", Name = "German" },
                    new Language { Code = "it", Name = "Italian" },
                    new Language { Code = "pt", Name = "Portuguese" },
                    new Language { Code = "ru", Name = "Russian" },
                    new Language { Code = "ja", Name = "Japanese" },
                    new Language { Code = "ko", Name = "Korean" },
                    new Language { Code = "zh-Hans", Name = "Chinese (Simplified)" },
                    new Language { Code = "zh-Hant", Name = "Chinese (Traditional)" },
                    new Language { Code = "ar", Name = "Arabic" },
                    new Language { Code = "hi", Name = "Hindi" },
                    new Language { Code = "nl", Name = "Dutch" },
                    new Language { Code = "pl", Name = "Polish" },
                    new Language { Code = "tr", Name = "Turkish" },
                    new Language { Code = "vi", Name = "Vietnamese" },
                    new Language { Code = "th", Name = "Thai" },
                    new Language { Code = "id", Name = "Indonesian" },
                    new Language { Code = "fi", Name = "Finnish" },
                };

                return await Task.FromResult(languages);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to fetch available languages: {ex.Message}", ex);
            }
        }
    }
}