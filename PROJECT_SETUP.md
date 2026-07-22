# Travel Translation App - C# Setup Guide

This guide walks you through creating the ASP.NET Core MVC project structure from scratch using Azure Translator (free translation API with 130+ languages).

## Step 1: Create the ASP.NET Core MVC Project

1. Open **Visual Studio 2022**
2. Click **Create a new project**
3. In the search box, search for **ASP.NET Core Web App**
4. Make sure to filter by:
   - **Language:** C#
   - **Platform:** Windows (or default)
   - **Project type:** Web
5. Select **ASP.NET Core Web App (Model-View-Controller)**
6. Click **Next**
7. Configure the project:
   - **Project name:** `TravelTranslationApp`
   - **Location:** Your desired folder
   - **Solution name:** `TravelTranslationApp`
8. Click **Next**
9. Select:
   - **.NET version:** .NET 8 (latest LTS)
   - **Authentication type:** Individual Accounts (for user login)
   - **HTTPS:** Check enabled ✅
   - **Docker:** Leave unchecked
10. Click **Create**

Visual Studio will scaffold the project automatically.

---

## Step 2: Install Required NuGet Packages

In the **Package Manager Console** (View → Other Windows → Package Manager Console), run:

```powershell
# Entity Framework Core - Compatible with .NET 8
Install-Package Microsoft.EntityFrameworkCore -Version 8.0.19
Install-Package Microsoft.EntityFrameworkCore.SqlServer -Version 8.0.19
Install-Package Microsoft.EntityFrameworkCore.Tools -Version 8.0.19

# Azure Translator API
Install-Package Azure.AI.Translation.Text

# HTTP client for API calls
Install-Package HttpClientFactory

# JSON handling
Install-Package Newtonsoft.Json

# Configuration
Install-Package Microsoft.Extensions.Configuration
Install-Package Microsoft.Extensions.Configuration.Json
```

**Note:** Use version 8.0.19 to match .NET 8. The template comes with EF Core pre-installed, so use the latest 8.0.x version.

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

        public DbSet<Translation> Translations { get; set; }
        public DbSet<UserPreference> UserPreferences { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // User-Translation relationship (using IdentityUser)
            builder.Entity<Translation>()
                .HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // User-UserPreference relationship (one-to-one)
            builder.Entity<UserPreference>()
                .HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(p => p.UserId)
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
  "AzureTranslator": {
    "Endpoint": "https://YOUR_REGION.api.cognitive.microsofttranslator.com/",
    "ApiKey": "YOUR_API_KEY_HERE"
  }
}
```

Replace `YOUR_REGION` and `YOUR_API_KEY_HERE` with your actual Azure Translator credentials.

---

## Step 6: Create the Translation Service Interface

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
        Task<List<Language>> GetAvailableLanguagesAsync();
    }

    public class Language
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
```

---

## Step 7: Create the Azure Translator Service

Create `Services/AzureTranslatorService.cs`:

```csharp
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
```

---

## Step 8: Register Services in Program.cs

Open `Program.cs` and update it. Make sure to add these using statements at the top:

```csharp
using TravelTranslationApp.Services;
using TravelTranslationApp.Data;
using Microsoft.AspNetCore.Identity;
```

Then find the section that says "Add services to the container" and add:

```csharp
// Register Azure Translator Service
builder.Services.AddScoped<ITranslationService, AzureTranslatorService>();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
```

Your full `Program.cs` should look something like this:

```csharp
using TravelTranslationApp.Services;
using TravelTranslationApp.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplicationBuilder.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Register Azure Translator Service
builder.Services.AddScoped<ITranslationService, AzureTranslatorService>();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
```

---

## Step 9: Create the Database Migration

In the **Package Manager Console**, run:

```powershell
Add-Migration InitialCreate
Update-Database
```

This will create the database schema with your tables.

---

## Step 10: Verify Project Structure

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
│   └── AzureTranslatorService.cs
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

## Step 11: Configure Azure Translator Credentials

Before running your application:

1. Create an [Azure Translator resource](https://portal.azure.com/)
2. Copy your API Key and Endpoint URL
3. Add them to `appsettings.json`:
   ```json
   "AzureTranslator": {
     "Endpoint": "https://YOUR_REGION.api.cognitive.microsofttranslator.com/",
     "ApiKey": "YOUR_API_KEY_HERE"
   }
   ```

---

## Step 12: Run the Project

1. Press **F5** or click **Start** in Visual Studio
2. Visual Studio will build and run the application
3. Navigate to `https://localhost:5001`
4. You should see the ASP.NET Core MVC homepage

---

## Troubleshooting

### NuGet Version Issues
- Always use version **8.0.19** for Entity Framework Core packages to match .NET 8
- The template comes with EF Core pre-installed, so use matching versions

### Database Issues
- If migration fails, delete the database file and try again
- For SQL Server LocalDB: `(localdb)\mssqllocaldb`
- Check Connection string in `appsettings.json`

### Translation API Errors
- Verify Azure credentials in `appsettings.json`
- Check internet connection
- Make sure language codes are lowercase (e.g., "es", "fr", "de")

---

## Next: Home Screen Development

Now you're ready to build the home screen! Follow `HOME_PAGE_DEVELOPMENT.md` to:

1. Create the home page with hero section
2. Build the user dashboard
3. Set up navigation and styling

See you there! 🚀
