using System.Collections.Generic;
using System.Threading.Tasks;

namespace TravelTranslationApp.Services
{
    public interface ITranslationService
    {
        Task<string> TranslateTextAsync(string text, string sourceLanguage, string targetLanguage);
        Task<List<string>> GetCountryLanguagesAsync(string countryCode);
        Task<Dictionary<string, string>> TranslateToMultipleLanguagesAsync(string text, List<string> targetLanguages);
        Task<List<Language>> GetAvailableLanguagesAsync();
    }

    public class Language
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}