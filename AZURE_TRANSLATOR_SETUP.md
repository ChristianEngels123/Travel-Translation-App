# Azure Translator Setup Guide

This guide provides everything you need to set up and use Azure Translator for free translation services supporting 130+ languages.

## What is Azure Translator?

Azure Translator is a cloud-based machine translation service that:
- ✅ Supports 130+ languages
- ✅ Has a free tier with monthly credits
- ✅ Easy C# SDK integration
- ✅ Works with all country language pairs
- ✅ Pay-as-you-go pricing ($15 per 1 million characters)

---

## Prerequisites

1. **Azure Account** (free account works fine)
   - Go to https://azure.microsoft.com/free/
   - Create a free account

2. **Visual Studio** with Azure SDK support

---

## Step 1: Create an Azure Translator Resource

1. Log in to [Azure Portal](https://portal.azure.com/)
2. Click **"Create a resource"** (or search for "Translator")
3. Search for **"Translator"** and click on it
4. Click **"Create"**
5. Fill in the form:
   - **Subscription:** Select your subscription
   - **Resource group:** Create new or select existing
     - Name: `translation-resources`
   - **Region:** Select closest to you (e.g., `East US`, `West Europe`, `Southeast Asia`)
   - **Name:** `travel-translation-app`
   - **Pricing tier:** 
     - **Free (F0)** - 2 million characters per month free (great for testing)
     - **Pay-As-You-Go (S1)** - Pay for what you use (~$15/1M characters)
6. Click **"Review + Create"** → **"Create"**
7. Wait for deployment to complete

---

## Step 2: Get Your API Key and Endpoint

Once the resource is deployed:

1. Go to your Translator resource in Azure Portal
2. Click **"Keys and Endpoint"** in the left menu
3. Copy:
   - **Key 1** (or Key 2) - This is your API Key
   - **Location/Region** - You'll need this for the endpoint

---

## Step 3: Set Up Environment Variables (Secure Method)

Instead of putting credentials in `appsettings.json`, use **User Secrets** for development:

### For Windows (Command Prompt or PowerShell):

```powershell
# Navigate to your project folder
cd path\to\TravelTranslationApp

# Initialize user secrets
dotnet user-secrets init

# Set the Azure Translator endpoint
dotnet user-secrets set "AzureTranslator:Endpoint" "https://YOUR_REGION.api.cognitive.microsofttranslator.com/"

# Set the API key
dotnet user-secrets set "AzureTranslator:ApiKey" "YOUR_API_KEY_HERE"
```

Replace:
- `YOUR_REGION` with your region code (e.g., `eastus`, `westeurope`, `southeastasia`)
- `YOUR_API_KEY_HERE` with your actual API key from Azure Portal

### For Mac/Linux:

Same commands as above in Terminal

---

## Step 4: Update appsettings.json (for Production)

For production, add to your `appsettings.json`:

```json
{
  "AzureTranslator": {
    "Endpoint": "https://YOUR_REGION.api.cognitive.microsofttranslator.com/",
    "ApiKey": "YOUR_API_KEY_HERE"
  }
}
```

**Note:** For development, user secrets will override these values automatically.

---

## Step 5: Install NuGet Package

Make sure you have the Azure Translator NuGet package installed:

```powershell
Install-Package Azure.AI.Translation.Text
```

---

## Step 6: Verify Connection

Create a simple test endpoint to verify the connection works:

In `Controllers/HomeController.cs`, add this method:

```csharp
public async Task<IActionResult> TestTranslation()
{
    try
    {
        var result = await _translationService.TranslateTextAsync("Hello", "en", "es");
        return Ok(new { success = true, translation = result });
    }
    catch (Exception ex)
    {
        return BadRequest(new { success = false, error = ex.Message });
    }
}
```

Then test by visiting: `https://localhost:5001/Home/TestTranslation`

---

## Free Tier Limits

If using the **Free (F0)** tier:
- ✅ **2 million characters per month**
- ✅ 1 request per second
- ✅ Perfect for testing and small projects

After 2 million characters, you need to upgrade to **Pay-As-You-Go** or wait for next month.

---

## Common Issues & Solutions

### "Access Denied" or "Invalid API Key"
- Verify key is copied correctly
- Make sure you're using Key 1 or Key 2 (not the endpoint)
- Check that credentials are set via user secrets or appsettings.json

### "Region not found" in endpoint
- Use your region code exactly as shown in Azure Portal
- Common codes: `eastus`, `westeurope`, `southeastasia`, `centralus`
- Format: `https://{region}.api.cognitive.microsofttranslator.com/`

### "Quota exceeded"
- You've used up your free tier (2M characters/month)
- Upgrade to Pay-As-You-Go tier
- Or wait for the month to reset

### Connection timeout
- Check internet connection
- Verify endpoint URL is correct
- Make sure port 443 (HTTPS) is not blocked

---

## Upgrade to Pay-As-You-Go

1. Go to your Translator resource in Azure Portal
2. Click **"Scale up"** in the left menu
3. Select the **"S1"** (Pay-As-You-Go) tier
4. Click **"Select"**
5. Your API key remains the same

You'll now be charged for usage beyond the free tier.

---

## Monitor Usage

To see how much of your quota you've used:

1. Go to Azure Portal
2. Navigate to your Translator resource
3. Click **"Metrics"** in the left menu
4. View your character usage

---

## Language Codes Reference

Azure Translator uses language codes like:

| Code | Language |
|------|----------|
| en | English |
| es | Spanish |
| fr | French |
| de | German |
| it | Italian |
| pt | Portuguese |
| ru | Russian |
| ja | Japanese |
| ko | Korean |
| zh-Hans | Chinese (Simplified) |
| zh-Hant | Chinese (Traditional) |
| ar | Arabic |
| hi | Hindi |

For a full list, see the `COUNTRY_LANGUAGES.md` file.

---

## Using the Service in Your Code

Example usage in a controller:

```csharp
[HttpPost]
public async Task<IActionResult> TranslateText(string text, string targetLanguage)
{
    try
    {
        var translated = await _translationService.TranslateTextAsync(text, "en", targetLanguage);
        return Ok(new { original = text, translated = translated });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}
```

---

## Next Steps

1. ✅ Create Azure Translator resource
2. ✅ Get API key and endpoint
3. ✅ Set credentials using user secrets
4. ✅ Test the connection
5. ✅ Start building your app!

Happy translating! 🌍