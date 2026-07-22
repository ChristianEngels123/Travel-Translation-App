using System;

namespace TravelTranslationApp.Models
{
    public class Translation
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string SourceText { get; set; }
        public string SourceLanguage { get; set; }
        public string TargetLanguage { get; set; }
        public string TranslatedText { get; set; }
        public DateTime TranslatedAt { get; set; }

        // Foreign key
        public virtual User User { get; set; }
    }
}