# Country Language Mapping Reference

This document provides a comprehensive mapping of countries to their official languages. This data is used in the Travel Companion feature to automatically select all official languages when a user picks a country.

## How to Use

In your `LibreTranslateService.cs`, the `GetCountryLanguagesAsync()` method uses this mapping. When a user selects a country code (e.g., "US", "DE", "IN"), the service returns all official languages for that country.

### Example Usage in Controller:

```csharp
[HttpPost]
public async Task<IActionResult> TranslateForCountry(string countryCode, string text)
{
    // Get all official languages for the country
    var languages = await _translationService.GetCountryLanguagesAsync(countryCode);
    
    // Translate to all those languages
    var results = await _translationService.TranslateToMultipleLanguagesAsync(text, languages);
    
    return Ok(results);
}
```

---

## Language Code Reference

| Code | Language |
|------|----------|
| af | Afrikaans |
| am | Amharic |
| ar | Arabic |
| be | Belarusian |
| bg | Bulgarian |
| bn | Bengali |
| cs | Czech |
| da | Danish |
| de | German |
| el | Greek |
| en | English |
| es | Spanish |
| et | Estonian |
| fa | Persian |
| fi | Finnish |
| fil | Filipino |
| fr | French |
| ga | Irish |
| gn | Guarani |
| gu | Gujarati |
| he | Hebrew |
| hi | Hindi |
| hu | Hungarian |
| id | Indonesian |
| it | Italian |
| ja | Japanese |
| kn | Kannada |
| ko | Korean |
| ku | Kurdish |
| ml | Malayalam |
| mr | Marathi |
| ms | Malay |
| nl | Dutch |
| no | Norwegian |
| or | Odia |
| pa | Punjabi |
| pl | Polish |
| pt | Portuguese |
| rm | Romansh |
| ro | Romanian |
| ru | Russian |
| sd | Sindhi |
| sk | Slovak |
| st | Southern Sotho |
| sv | Swedish |
| sw | Swahili |
| ta | Tamil |
| te | Telugu |
| th | Thai |
| tn | Tswana |
| ts | Tsonga |
| tr | Turkish |
| uk | Ukrainian |
| ur | Urdu |
| ve | Venda |
| vi | Vietnamese |
| xh | Xhosa |
| zh | Chinese |
| zu | Zulu |

---

## Countries by Region

### North America

| Country | Code | Official Languages |
|---------|------|-------------------|
| United States | US | English |
| Canada | CA | English, French |
| Mexico | MX | Spanish |

### Central America & Caribbean

| Country | Code | Official Languages |
|---------|------|-------------------|
| Belize | BZ | English |
| Costa Rica | CR | Spanish |
| Guatemala | GT | Spanish |
| Honduras | HN | Spanish |
| Nicaragua | NI | Spanish |
| Panama | PA | Spanish |
| El Salvador | SV | Spanish |

### South America

| Country | Code | Official Languages |
|---------|------|-------------------|
| Argentina | AR | Spanish |
| Bolivia | BO | Spanish |
| Brazil | BR | Portuguese |
| Chile | CL | Spanish |
| Colombia | CO | Spanish |
| Ecuador | EC | Spanish |
| Guyana | GY | English |
| Paraguay | PY | Spanish, Guarani |
| Peru | PE | Spanish |
| Suriname | SR | Dutch |
| Uruguay | UY | Spanish |
| Venezuela | VE | Spanish |
| French Guiana | GF | French |

### Western Europe

| Country | Code | Official Languages |
|---------|------|-------------------|
| Austria | AT | German |
| Belgium | BE | Dutch, French, German |
| France | FR | French |
| Germany | DE | German |
| Ireland | IE | English, Irish |
| Italy | IT | Italian |
| Luxembourg | LU | Luxembourgish |
| Netherlands | NL | Dutch |
| Portugal | PT | Portuguese |
| Spain | ES | Spanish |
| Switzerland | CH | German, French, Italian, Romansh |
| United Kingdom | GB | English |

### Central & Eastern Europe

| Country | Code | Official Languages |
|---------|------|-------------------|
| Belarus | BY | Belarusian, Russian |
| Bulgaria | BG | Bulgarian |
| Croatia | HR | Croatian |
| Czech Republic | CZ | Czech |
| Estonia | EE | Estonian |
| Hungary | HU | Hungarian |
| Latvia | LV | Latvian |
| Lithuania | LT | Lithuanian |
| Poland | PL | Polish |
| Romania | RO | Romanian |
| Russia | RU | Russian |
| Slovakia | SK | Slovak |
| Slovenia | SI | Slovenian |
| Ukraine | UA | Ukrainian, Russian |

### Middle East & Central Asia

| Country | Code | Official Languages |
|---------|------|-------------------|
| Afghanistan | AF | Pashto, Dari |
| Azerbaijan | AZ | Azerbaijani |
| Bahrain | BH | Arabic |
| Georgia | GE | Georgian |
| Iran | IR | Persian |
| Iraq | IQ | Arabic, Kurdish |
| Israel | IL | Hebrew, Arabic |
| Jordan | JO | Arabic |
| Kazakhstan | KZ | Kazakh |
| Kuwait | KW | Arabic |
| Kyrgyzstan | KG | Kyrgyz |
| Lebanon | LB | Arabic |
| Oman | OM | Arabic |
| Qatar | QA | Arabic |
| Saudi Arabia | SA | Arabic |
| Syria | SY | Arabic |
| Tajikistan | TJ | Tajik |
| Turkey | TR | Turkish |
| Turkmenistan | TM | Turkmen |
| United Arab Emirates | AE | Arabic, English |
| Uzbekistan | UZ | Uzbek |
| Yemen | YE | Arabic |

### South Asia

| Country | Code | Official Languages |
|---------|------|-------------------|
| Afghanistan | AF | Pashto, Dari |
| Bangladesh | BD | Bengali |
| India | IN | Hindi, English, Bengali, Telugu, Marathi, Tamil, Gujarati, Kannada, Malayalam, Odia, Punjabi, Urdu |
| Maldives | MV | Dhivehi |
| Nepal | NP | Nepali |
| Pakistan | PK | Urdu, English, Punjabi, Sindhi, Pashto |
| Sri Lanka | LK | Sinhala, Tamil |

### East Asia

| Country | Code | Official Languages |
|---------|------|-------------------|
| China | CN | Chinese (Mandarin) |
| Hong Kong | HK | Chinese, English |
| Japan | JP | Japanese |
| Mongolia | MN | Mongolian |
| North Korea | KP | Korean |
| South Korea | KR | Korean |
| Taiwan | TW | Chinese (Mandarin) |

### Southeast Asia

| Country | Code | Official Languages |
|---------|------|-------------------|
| Brunei | BN | Malay, English |
| Cambodia | KH | Khmer |
| Indonesia | ID | Indonesian |
| Laos | LA | Lao |
| Malaysia | MY | Malay, English |
| Myanmar | MM | Burmese |
| Philippines | PH | Filipino, English |
| Singapore | SG | English, Chinese, Malay, Tamil |
| Thailand | TH | Thai |
| Timor-Leste | TL | Portuguese |
| Vietnam | VN | Vietnamese |

### Africa

| Country | Code | Official Languages |
|---------|------|-------------------|
| Algeria | DZ | Arabic, French |
| Angola | AO | Portuguese |
| Benin | BJ | French |
| Botswana | BW | English, Setswana |
| Burkina Faso | BF | French |
| Burundi | BI | Kirundi, French, English |
| Cameroon | CM | French, English |
| Cape Verde | CV | Portuguese |
| Central African Republic | CF | French, Sango |
| Chad | TD | French, Arabic |
| Comoros | KM | Comorian, French, Arabic |
| Democratic Republic of Congo | CD | French |
| Republic of Congo | CG | French |
| Côte d'Ivoire | CI | French |
| Djibouti | DJ | French, Arabic |
| Egypt | EG | Arabic |
| Equatorial Guinea | GQ | Spanish, French, Portuguese |
| Eritrea | ER | Tigrinya, Arabic, English |
| Eswatini | SZ | English, Siswati |
| Ethiopia | ET | Amharic |
| Gabon | GA | French |
| Gambia | GM | English |
| Ghana | GH | English |
| Guinea | GN | French |
| Guinea-Bissau | GW | Portuguese |
| Kenya | KE | Swahili, English |
| Lesotho | LS | English, Sesotho |
| Liberia | LR | English |
| Libya | LY | Arabic |
| Madagascar | MG | Malagasy, French |
| Malawi | MW | English |
| Mali | ML | French |
| Mauritania | MR | Arabic, French |
| Mauritius | MU | English |
| Morocco | MA | Arabic, French |
| Mozambique | MZ | Portuguese |
| Namibia | NA | English |
| Niger | NE | French |
| Nigeria | NG | English |
| Rwanda | RW | Kinyarwanda, French, English, Swahili |
| Senegal | SN | French |
| Seychelles | SC | Seychellois Creole, English, French |
| Sierra Leone | SL | English |
| Somalia | SO | Somali, Arabic |
| South Africa | ZA | Afrikaans, English, Southern Sotho, Tswana, Tsonga, Venda, Xhosa, Zulu, Ndebele |
| South Sudan | SS | English |
| Sudan | SD | Arabic, English |
| Tanzania | TZ | Swahili, English |
| Togo | TG | French |
| Tunisia | TN | Arabic, French |
| Uganda | UG | English, Swahili |
| Zambia | ZM | English |
| Zimbabwe | ZW | English |

### Oceania

| Country | Code | Official Languages |
|---------|------|-------------------|
| Australia | AU | English |
| Fiji | FJ | English, Fijian |
| Kiribati | KI | English |
| Marshall Islands | MH | English |
| Micronesia | FM | English |
| Nauru | NR | English |
| New Zealand | NZ | English, Māori |
| Palau | PW | English |
| Papua New Guinea | PG | English |
| Samoa | WS | English, Samoan |
| Solomon Islands | SB | English |
| Tonga | TO | English, Tonga |
| Tuvalu | TV | English |
| Vanuatu | VU | Bislama, English, French |

---

## Using This Data

The `LibreTranslateService.cs` includes all these country-language mappings. If you need to add more countries or update existing ones, simply update the `countryLanguages` dictionary in the `GetCountryLanguagesAsync()` method.

### Example: Adding a new country

```csharp
// In LibreTranslateService.cs, in the GetCountryLanguagesAsync method:
{ "MY_NEW_CODE", new List<string> { "lang1", "lang2" } }
```

---

## Notes

- Language codes are ISO 639-1 codes (2-letter codes)
- Country codes are ISO 3166-1 alpha-2 codes
- Some countries have multiple official languages (e.g., Switzerland, India, South Africa)
- For countries with many official languages, the Travel Companion feature will translate to all of them

---

## Resources

For more information on language and country codes:
- ISO 639 (Languages): https://en.wikipedia.org/wiki/ISO_639
- ISO 3166 (Countries): https://en.wikipedia.org/wiki/ISO_3166-1
