namespace TravelTranslationApp.Models
{
    public class UserPreference
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string DefaultSourceLanguage { get; set; } = "en";
        public string DefaultTargetLanguage { get; set; } = "es";
        public string Theme { get; set; } = "light";
        public bool SaveHistory { get; set; } = true;

        // Foreign key
        public virtual User User { get; set; }
    }
}