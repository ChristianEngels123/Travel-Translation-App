# Travel Translation App - C# Setup Guide

This guide walks you through creating the ASP.NET Core MVC project structure from scratch.

## Step 1: Create the ASP.NET Core MVC Project

1. Open **Visual Studio 2022**
2. Click **Create a new project**
3. Search for **ASP.NET Core Web App (Model-View-Controller)**
4. Click **Next**
5. Configure the project:
   - **Project name:** `TravelTranslationApp`
   - **Location:** Your desired folder
   - **Solution name:** `TravelTranslationApp`
6. Click **Next**
7. Select:
   - **.NET version:** .NET 6 or .NET 7 (LTS recommended)
   - **Authentication type:** Individual Accounts (for user login)
   - **HTTPS:** Check enabled
   - **Docker:** Leave unchecked for now
8. Click **Create**

Visual Studio will scaffold the project automatically.

---

## Step 2: Install Required NuGet Packages

In the **Package Manager Console** (View → Other Windows → Package Manager Console), run:

```powershell
# Entity Framework Core
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools

# Translation API - Google
Install-Package Google.Cloud.Translation.V2

# Translation API - Azure (if choosing Azure instead)
Install-Package Azure.AI.Translation.Text

# HTTP client for API calls
Install-Package HttpClientFactory

# Configuration
Install-Package Microsoft.Extensions.Configuration
Install-Package Microsoft.Extensions.Configuration.Json
```

---

## Step 3: Create the Database Models

Create a `Models` folder (if it doesn't exist) and add these files:

### `Models/User.cs`
```csharp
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
```

### `Models/Translation.cs`
```csharp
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
```

### `Models/UserPreference.cs`
```csharp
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
```

---

## Step 4: Create the DbContext

Create `Data/ApplicationDbContext.cs`:

```csharp
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelTranslationApp.Models;

namespace TravelTranslationApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Translation> Translations { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User-Translation relationship
            builder.Entity<Translation>()
                .HasOne(t => t.User)
                .WithMany(u => u.Translations)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User-UserPreference relationship (one-to-one)
            builder.Entity<UserPreference>()
                .HasOne(p => p.User)
                .WithOne(u => u.UserPreference)
                .HasForeignKey<UserPreference>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
```

---

## Step 5: Update appsettings.json

Replace the contents of `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TravelTranslationAppDb;Trusted_Connection=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "GoogleTranslate": {
    "ApiKey": "YOUR_GOOGLE_API_KEY_HERE"
  },
  "AzureTranslator": {
    "ApiKey": "YOUR_AZURE_API_KEY_HERE",
    "Endpoint": "https://YOUR_REGION.tts.speech.microsoft.com/"
  }
}
```

---

## Step 6: Create the Translation Service

Create `Services/ITranslationService.cs`:

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TravelTranslationApp.Services
{
    public interface ITranslationService
    {
        Task<string> TranslateTextAsync(string text, string sourceLanguage, string targetLanguage);
        Task<List<string>> GetCountryLanguagesAsync(string countryCode);
        Task<Dictionary<string, string>> TranslateToMultipleLanguagesAsync(string text, List<string> targetLanguages);
    }
}
```

Create `Services/GoogleTranslationService.cs`:

```csharp
using Google.Cloud.Translation.V2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TravelTranslationApp.Services
{
    public class GoogleTranslationService : ITranslationService
    {
        private readonly TranslationClient _translationClient;

        public GoogleTranslationService(string apiKey)
        {
            // Initialize with API key (set via environment or configuration)
            _translationClient = TranslationClient.Create();
        }

        public async Task<string> TranslateTextAsync(string text, string sourceLanguage, string targetLanguage)
        {
            try
            {
                var response = await _translationClient.TranslateTextAsync(
                    text,
                    targetLanguage,
                    sourceLanguage: sourceLanguage);

                return response.TranslatedText;
            }
            catch (Exception ex)
            {
                throw new Exception($"Translation failed: {ex.Message}");
            }
        }

        public async Task<List<string>> GetCountryLanguagesAsync(string countryCode)
        {
            // This would need to be implemented with a data source or API
            // For now, return a hardcoded example
            var countryLanguages = new Dictionary<string, List<string>>
            {
                { "US", new List<string> { "en" } },
                { "ES", new List<string> { "es" } },
                { "MX", new List<string> { "es" } },
                { "FR", new List<string> { "fr" } },
                { "DE", new List<string> { "de" } },
                { "BE", new List<string> { "nl", "fr", "de" } },
                { "IN", new List<string> { "hi", "en", "ta", "te", "mr", "gu", "kn", "ml", "bn" } },
                // Add more countries as needed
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
                var translated = await TranslateTextAsync(text, "auto", language);
                results[language] = translated;
            }

            return results;
        }
    }
}
```

---

## Step 7: Register Services in Program.cs

Open `Program.cs` and add the services:

```csharp
// Add services to the container
builder.Services.AddScoped<ITranslationService, GoogleTranslationService>();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ... rest of the existing code
```

---

## Step 8: Create the Database Migration

In the **Package Manager Console**, run:

```powershell
Add-Migration InitialCreate
Update-Database
```

This will create the database schema with your tables.

---

## Step 9: Verify Project Structure

Your project should now look like:

```
TravelTranslationApp/
├── Controllers/
│   ├── HomeController.cs
│   └── ...
├── Models/
│   ├── User.cs
│   ├── Translation.cs
│   └── UserPreference.cs
├── Services/
│   ├── ITranslationService.cs
│   └── GoogleTranslationService.cs
├── Views/
│   ├── Home/
│   └── ...
├── Data/
│   └── ApplicationDbContext.cs
├── wwwroot/
├── appsettings.json
├── Program.cs
└── TravelTranslationApp.csproj
```

---

## Step 10: Run the Project

1. Press **F5** or click **Start**
2. Visual Studio will build and run the application
3. Navigate to `https://localhost:5001`
4. You should see the default ASP.NET Core MVC homepage

---

## Next: Home Screen Development

Now you're ready to start on the `home-screen` branch!

Switch to the branch:
```bash
git checkout home-screen
```

Then start designing and implementing your home page UI and navigation.
