using System;
using System.Collections.Generic;

namespace TravelTranslationApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<Translation> Translations { get; set; } = new List<Translation>();
        public virtual UserPreference UserPreference { get; set; }
    }
}