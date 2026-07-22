# Home Screen Development Guide

This guide walks you through building the home page for the Travel Translation App. The home page will serve as the main dashboard and navigation hub for all features.

## Overview

The home page should include:
- **Navigation bar** - Links to all main features
- **Hero section** - Welcome message and app description
- **Quick action buttons** - Direct access to main features
- **Recent translations** - Show user's last few translations
- **Feature cards** - Showcase the main features of the app

---

## Step 1: Update the HomeController

Open `Controllers/HomeController.cs` and replace it with:

```csharp
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TravelTranslationApp.Data;
using TravelTranslationApp.Services;
using System.Threading.Tasks;
using System.Linq;
using System.Security.Claims;

namespace TravelTranslationApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITranslationService _translationService;
        private readonly ApplicationDbContext _context;

        public HomeController(ITranslationService translationService, ApplicationDbContext context)
        {
            _translationService = translationService;
            _context = context;
        }

        // Home page (accessible to everyone)
        public IActionResult Index()
        {
            return View();
        }

        // Dashboard (only for authenticated users)
        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            // Get user's recent translations (last 5)
            var recentTranslations = _context.Translations
                .Where(t => t.UserId.ToString() == userId)
                .OrderByDescending(t => t.TranslatedAt)
                .Take(5)
                .ToList();

            ViewBag.RecentTranslations = recentTranslations;
            ViewBag.TranslationCount = _context.Translations.Where(t => t.UserId.ToString() == userId).Count();

            return View();
        }

        // Privacy page
        public IActionResult Privacy()
        {
            return View();
        }

        // Error page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
```

---

## Step 2: Create the Home Page View

Create a new file `Views/Home/Index.cshtml`:

```html
@{
    ViewData["Title"] = "Home";
}

<div class="home-container">
    <!-- Hero Section -->
    <section class="hero-section">
        <div class="hero-content">
            <h1 class="hero-title">Welcome to Travel Translation</h1>
            <p class="hero-subtitle">
                Break language barriers and explore the world with confidence
            </p>
            <p class="hero-description">
                Translate between any languages and discover official languages of countries around the world
            </p>
            
            @if (User.Identity.IsAuthenticated)
            {
                <div class="hero-buttons">
                    <a href="@Url.Action("Dashboard")" class="btn btn-primary btn-lg">
                        Go to Dashboard
                    </a>
                </div>
            }
            else
            {
                <div class="hero-buttons">
                    <a href="/Identity/Account/Register" class="btn btn-primary btn-lg">
                        Get Started
                    </a>
                    <a href="/Identity/Account/Login" class="btn btn-secondary btn-lg">
                        Sign In
                    </a>
                </div>
            }
        </div>
        <div class="hero-image">
            <div class="globe-icon">🌍</div>
        </div>
    </section>

    <!-- Features Section -->
    <section class="features-section">
        <div class="container">
            <h2 class="section-title">Our Features</h2>
            
            <div class="features-grid">
                <!-- Feature 1: Translation -->
                <div class="feature-card">
                    <div class="feature-icon">🌐</div>
                    <h3 class="feature-title">Universal Translation</h3>
                    <p class="feature-description">
                        Translate between any two languages with our powerful translation engine.
                        Supports 130+ languages worldwide.
                    </p>
                </div>

                <!-- Feature 2: Travel Companion -->
                <div class="feature-card">
                    <div class="feature-icon">✈️</div>
                    <h3 class="feature-title">Travel Companion</h3>
                    <p class="feature-description">
                        Select any country and instantly translate to all its official languages.
                        Perfect for international travel and business.
                    </p>
                </div>

                <!-- Feature 3: History -->
                <div class="feature-card">
                    <div class="feature-icon">📚</div>
                    <h3 class="feature-title">Translation History</h3>
                    <p class="feature-description">
                        Keep track of all your translations. Access your history anytime and learn from past translations.
                    </p>
                </div>

                <!-- Feature 4: Personalization -->
                <div class="feature-card">
                    <div class="feature-icon">⚙️</div>
                    <h3 class="feature-title">Personalization</h3>
                    <p class="feature-description">
                        Customize your experience with user preferences, default languages, and theme settings.
                    </p>
                </div>
            </div>
        </div>
    </section>

    <!-- Quick Actions Section (Only shown to authenticated users) -->
    @if (User.Identity.IsAuthenticated)
    {
        <section class="quick-actions-section">
            <div class="container">
                <h2 class="section-title">Quick Actions</h2>
                
                <div class="quick-actions-grid">
                    <a href="/Translation/Translate" class="quick-action-card">
                        <div class="action-icon">🌐</div>
                        <div class="action-text">
                            <h3>Translate</h3>
                            <p>Start a new translation</p>
                        </div>
                    </a>

                    <a href="/TravelCompanion/SelectCountry" class="quick-action-card">
                        <div class="action-icon">✈️</div>
                        <div class="action-text">
                            <h3>Travel Companion</h3>
                            <p>Translate for a country</p>
                        </div>
                    </a>

                    <a href="/History/View" class="quick-action-card">
                        <div class="action-icon">📚</div>
                        <div class="action-text">
                            <h3>View History</h3>
                            <p>See past translations</p>
                        </div>
                    </a>

                    <a href="/Profile/Edit" class="quick-action-card">
                        <div class="action-icon">👤</div>
                        <div class="action-text">
                            <h3>My Profile</h3>
                            <p>Manage your account</p>
                        </div>
                    </a>
                </div>
            </div>
        </section>
    }

    <!-- CTA Section -->
    <section class="cta-section">
        <div class="cta-content">
            <h2>Ready to Start Translating?</h2>
            <p>Join thousands of users who are breaking language barriers worldwide</p>
            @if (!User.Identity.IsAuthenticated)
            {
                <a href="/Identity/Account/Register" class="btn btn-primary btn-lg">
                    Create Free Account
                </a>
            }
            else
            {
                <a href="@Url.Action("Dashboard")" class="btn btn-primary btn-lg">
                    Go to Dashboard
                </a>
            }
        </div>
    </section>
</div>
```

---

## Step 3: Create the Dashboard View

Create a new file `Views/Home/Dashboard.cshtml`:

```html
@{
    ViewData["Title"] = "Dashboard";
}

<div class="dashboard-container">
    <!-- Welcome Header -->
    <section class="dashboard-header">
        <div class="welcome-section">
            <h1>Welcome back, @User.Identity.Name!</h1>
            <p>Here's your translation dashboard</p>
        </div>
    </section>

    <!-- Stats Section -->
    <section class="dashboard-stats">
        <div class="stat-card">
            <div class="stat-icon">📊</div>
            <div class="stat-content">
                <h3>Total Translations</h3>
                <p class="stat-number">@ViewBag.TranslationCount</p>
            </div>
        </div>

        <div class="stat-card">
            <div class="stat-icon">🌐</div>
            <div class="stat-content">
                <h3>Languages Used</h3>
                <p class="stat-number">@(ViewBag.RecentTranslations?.Count() ?? 0)</p>
            </div>
        </div>

        <div class="stat-card">
            <div class="stat-icon">✈️</div>
            <div class="stat-content">
                <h3>Countries Explored</h3>
                <p class="stat-number">Coming Soon</p>
            </div>
        </div>
    </section>

    <!-- Quick Start Section -->
    <section class="dashboard-quick-start">
        <h2>Quick Start</h2>
        <div class="quick-start-buttons">
            <a href="/Translation/Translate" class="btn-action">
                <span class="action-icon">🌐</span>
                <span>New Translation</span>
            </a>
            <a href="/TravelCompanion/SelectCountry" class="btn-action">
                <span class="action-icon">✈️</span>
                <span>Travel Companion</span>
            </a>
            <a href="/History/View" class="btn-action">
                <span class="action-icon">📚</span>
                <span>View History</span>
            </a>
        </div>
    </section>

    <!-- Recent Translations -->
    <section class="dashboard-recent">
        <h2>Recent Translations</h2>
        @if (ViewBag.RecentTranslations != null && ViewBag.RecentTranslations.Count > 0)
        {
            <div class="translations-list">
                @foreach (var translation in ViewBag.RecentTranslations)
                {
                    <div class="translation-item">
                        <div class="translation-languages">
                            <span class="language-badge">@translation.SourceLanguage</span>
                            <span class="arrow">→</span>
                            <span class="language-badge">@translation.TargetLanguage</span>
                        </div>
                        <div class="translation-text">
                            <p class="source-text">@translation.SourceText</p>
                            <p class="translated-text">@translation.TranslatedText</p>
                        </div>
                        <div class="translation-date">
                            @translation.TranslatedAt.ToString("MMM dd, yyyy")
                        </div>
                    </div>
                }
            </div>
        }
        else
        {
            <div class="no-translations">
                <p>No translations yet. <a href="/Translation/Translate">Start translating now!</a></p>
            </div>
        }
    </section>
</div>
```

---

## Step 4: Update the Shared Layout

Open `Views/Shared/_Layout.cshtml` and replace it with:

```html
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>@ViewData["Title"] - Travel Translation App</title>
    <link rel="stylesheet" href="~/lib/bootstrap/dist/css/bootstrap.min.css" />
    <link rel="stylesheet" href="~/css/site.css" asp-append-version="true" />
    <link rel="stylesheet" href="~/css/home.css" asp-append-version="true" />
    <link rel="stylesheet" href="~/css/dashboard.css" asp-append-version="true" />
</head>
<body>
    <!-- Navigation Bar -->
    <nav class="navbar navbar-expand-lg navbar-light bg-light navbar-custom">
        <div class="container-fluid">
            <a class="navbar-brand" href="/">
                <span class="brand-icon">🌍</span>
                Travel Translation
            </a>
            <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
                <span class="navbar-toggler-icon"></span>
            </button>
            <div class="collapse navbar-collapse" id="navbarNav">
                <ul class="navbar-nav ms-auto">
                    @if (User.Identity.IsAuthenticated)
                    {
                        <li class="nav-item">
                            <a class="nav-link" href="@Url.Action("Dashboard", "Home")">Dashboard</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="/Translation/Translate">Translate</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="/TravelCompanion/SelectCountry">Travel Companion</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" href="/History/View">History</a>
                        </li>
                        <li class="nav-item dropdown">
                            <a class="nav-link dropdown-toggle" href="#" id="userMenu" role="button" data-bs-toggle="dropdown">
                                <span class="user-icon">👤</span> @User.Identity.Name
                            </a>
                            <ul class="dropdown-menu dropdown-menu-end">
                                <li><a class="dropdown-item" href="/Profile/Edit">My Profile</a></li>
                                <li><a class="dropdown-item" href="/Settings/Edit">Settings</a></li>
                                <li><hr class="dropdown-divider"></li>
                                <li><a class="dropdown-item" href="/Identity/Account/Logout">Logout</a></li>
                            </ul>
                        </li>
                    }
                    else
                    {
                        <li class="nav-item">
                            <a class="nav-link" href="/Identity/Account/Login">Sign In</a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link btn-sign-up" href="/Identity/Account/Register">Sign Up</a>
                        </li>
                    }
                </ul>
            </div>
        </div>
    </nav>

    <!-- Main Content -->
    <main>
        @RenderBody()
    </main>

    <!-- Footer -->
    <footer class="footer">
        <div class="container">
            <div class="footer-content">
                <div class="footer-section">
                    <h4>Travel Translation</h4>
                    <p>Breaking language barriers worldwide</p>
                </div>
                <div class="footer-section">
                    <h4>Quick Links</h4>
                    <ul>
                        <li><a href="/">Home</a></li>
                        <li><a href="/Home/Privacy">Privacy</a></li>
                        <li><a href="#">About</a></li>
                    </ul>
                </div>
                <div class="footer-section">
                    <h4>Follow Us</h4>
                    <ul>
                        <li><a href="#">Twitter</a></li>
                        <li><a href="#">Facebook</a></li>
                        <li><a href="#">LinkedIn</a></li>
                    </ul>
                </div>
            </div>
            <div class="footer-bottom">
                <p>&copy; 2026 Travel Translation App. All rights reserved.</p>
            </div>
        </div>
    </footer>

    <script src="~/lib/jquery/dist/jquery.min.js"></script>
    <script src="~/lib/bootstrap/dist/js/bootstrap.bundle.min.js"></script>
    <script src="~/js/site.js" asp-append-version="true"></script>
    @await RenderSectionAsync("Scripts", required: false)
</body>
</html>
```

---

## Step 5: Create Custom CSS for Home Page

Create `wwwroot/css/home.css`:

```css
/* Hero Section */
.hero-section {
    display: grid;
    grid-template-columns: 1fr 1fr;
    align-items: center;
    gap: 4rem;
    padding: 6rem 2rem;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
}

.hero-content {
    z-index: 10;
}

.hero-title {
    font-size: 3.5rem;
    font-weight: 700;
    margin-bottom: 1.5rem;
    line-height: 1.2;
}

.hero-subtitle {
    font-size: 1.5rem;
    margin-bottom: 1rem;
    opacity: 0.95;
}

.hero-description {
    font-size: 1.1rem;
    margin-bottom: 2rem;
    opacity: 0.85;
    line-height: 1.6;
}

.hero-buttons {
    display: flex;
    gap: 1rem;
    flex-wrap: wrap;
}

.hero-image {
    display: flex;
    justify-content: center;
    align-items: center;
}

.globe-icon {
    font-size: 10rem;
    animation: float 3s ease-in-out infinite;
}

@keyframes float {
    0%, 100% {
        transform: translateY(0);
    }
    50% {
        transform: translateY(-20px);
    }
}

/* Features Section */
.features-section {
    padding: 6rem 2rem;
    background-color: #f8f9fa;
}

.section-title {
    font-size: 2.5rem;
    font-weight: 700;
    text-align: center;
    margin-bottom: 4rem;
    color: #333;
}

.features-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
    gap: 2rem;
    max-width: 1200px;
    margin: 0 auto;
}

.feature-card {
    background: white;
    border-radius: 12px;
    padding: 2.5rem;
    text-align: center;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
    transition: transform 0.3s ease, box-shadow 0.3s ease;
}

.feature-card:hover {
    transform: translateY(-10px);
    box-shadow: 0 12px 20px rgba(0, 0, 0, 0.15);
}

.feature-icon {
    font-size: 3rem;
    margin-bottom: 1.5rem;
}

.feature-title {
    font-size: 1.5rem;
    font-weight: 600;
    margin-bottom: 1rem;
    color: #333;
}

.feature-description {
    color: #666;
    line-height: 1.6;
    font-size: 1rem;
}

/* Quick Actions Section */
.quick-actions-section {
    padding: 6rem 2rem;
    background-color: white;
}

.quick-actions-grid {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
    gap: 2rem;
    max-width: 1200px;
    margin: 0 auto;
}

.quick-action-card {
    display: flex;
    align-items: center;
    gap: 1.5rem;
    padding: 2rem;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    border-radius: 12px;
    color: white;
    text-decoration: none;
    transition: transform 0.3s ease, box-shadow 0.3s ease;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.quick-action-card:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 20px rgba(102, 126, 234, 0.3);
    color: white;
}

.action-icon {
    font-size: 2.5rem;
}

.action-text h3 {
    margin: 0;
    font-weight: 600;
    font-size: 1.25rem;
}

.action-text p {
    margin: 0.5rem 0 0 0;
    opacity: 0.9;
}

/* CTA Section */
.cta-section {
    padding: 6rem 2rem;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
    text-align: center;
}

.cta-content h2 {
    font-size: 2.5rem;
    font-weight: 700;
    margin-bottom: 1rem;
}

.cta-content p {
    font-size: 1.25rem;
    margin-bottom: 2rem;
    opacity: 0.95;
}

/* Buttons */
.btn-primary {
    background-color: #667eea;
    border-color: #667eea;
    color: white;
}

.btn-primary:hover {
    background-color: #5568d3;
    border-color: #5568d3;
    color: white;
}

.btn-secondary {
    background-color: white;
    border-color: white;
    color: #667eea;
}

.btn-secondary:hover {
    background-color: #f0f0f0;
    border-color: #f0f0f0;
    color: #667eea;
}

.btn-lg {
    padding: 0.75rem 2rem;
    font-size: 1.1rem;
    font-weight: 600;
}

/* Navbar */
.navbar-custom {
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.navbar-brand {
    font-weight: 700;
    font-size: 1.5rem;
    color: #667eea !important;
}

.brand-icon {
    font-size: 1.8rem;
    margin-right: 0.5rem;
}

.btn-sign-up {
    background-color: #667eea;
    color: white !important;
    padding: 0.5rem 1.5rem;
    border-radius: 6px;
    transition: background-color 0.3s ease;
}

.btn-sign-up:hover {
    background-color: #5568d3;
}

/* Responsive */
@media (max-width: 768px) {
    .hero-section {
        grid-template-columns: 1fr;
        padding: 3rem 1rem;
    }

    .hero-title {
        font-size: 2rem;
    }

    .hero-subtitle {
        font-size: 1.25rem;
    }

    .globe-icon {
        font-size: 6rem;
    }

    .hero-buttons {
        flex-direction: column;
    }

    .section-title {
        font-size: 1.75rem;
    }

    .features-grid,
    .quick-actions-grid {
        grid-template-columns: 1fr;
    }
}
```

---

## Step 6: Create Custom CSS for Dashboard

Create `wwwroot/css/dashboard.css`:

```css
/* Dashboard Container */
.dashboard-container {
    padding: 2rem;
    max-width: 1200px;
    margin: 0 auto;
}

/* Dashboard Header */
.dashboard-header {
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
    padding: 3rem;
    border-radius: 12px;
    margin-bottom: 3rem;
}

.welcome-section h1 {
    font-size: 2.5rem;
    font-weight: 700;
    margin-bottom: 0.5rem;
}

.welcome-section p {
    font-size: 1.1rem;
    opacity: 0.9;
}

/* Dashboard Stats */
.dashboard-stats {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
    gap: 2rem;
    margin-bottom: 3rem;
}

.stat-card {
    background: white;
    border-radius: 12px;
    padding: 2rem;
    display: flex;
    gap: 1.5rem;
    align-items: center;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.stat-icon {
    font-size: 2.5rem;
}

.stat-content h3 {
    font-size: 0.9rem;
    color: #666;
    margin: 0;
    font-weight: 600;
    text-transform: uppercase;
    letter-spacing: 1px;
}

.stat-number {
    font-size: 2rem;
    font-weight: 700;
    color: #667eea;
    margin: 0.5rem 0 0 0;
}

/* Quick Start Section */
.dashboard-quick-start {
    background: white;
    padding: 2.5rem;
    border-radius: 12px;
    margin-bottom: 3rem;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.dashboard-quick-start h2 {
    font-size: 1.5rem;
    font-weight: 700;
    margin-bottom: 2rem;
    color: #333;
}

.quick-start-buttons {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
    gap: 1.5rem;
}

.btn-action {
    display: flex;
    flex-direction: column;
    align-items: center;
    justify-content: center;
    gap: 1rem;
    padding: 2rem;
    background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
    color: white;
    text-decoration: none;
    border-radius: 12px;
    transition: transform 0.3s ease, box-shadow 0.3s ease;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.btn-action:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 20px rgba(102, 126, 234, 0.3);
    color: white;
}

.action-icon {
    font-size: 2rem;
}

.btn-action span:last-child {
    font-weight: 600;
    font-size: 1.1rem;
}

/* Recent Translations Section */
.dashboard-recent {
    background: white;
    padding: 2.5rem;
    border-radius: 12px;
    box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
}

.dashboard-recent h2 {
    font-size: 1.5rem;
    font-weight: 700;
    margin-bottom: 2rem;
    color: #333;
}

.translations-list {
    display: flex;
    flex-direction: column;
    gap: 1.5rem;
}

.translation-item {
    display: grid;
    grid-template-columns: auto 1fr auto;
    gap: 2rem;
    align-items: center;
    padding: 1.5rem;
    background: #f8f9fa;
    border-radius: 8px;
    border-left: 4px solid #667eea;
}

.translation-languages {
    display: flex;
    align-items: center;
    gap: 0.75rem;
    min-width: 150px;
}

.language-badge {
    background-color: #667eea;
    color: white;
    padding: 0.5rem 1rem;
    border-radius: 20px;
    font-weight: 600;
    font-size: 0.9rem;
    text-transform: uppercase;
}

.arrow {
    color: #667eea;
    font-weight: bold;
    font-size: 1.25rem;
}

.translation-text {
    display: flex;
    flex-direction: column;
    gap: 0.75rem;
}

.source-text {
    color: #666;
    margin: 0;
    font-size: 0.95rem;
}

.translated-text {
    color: #333;
    margin: 0;
    font-weight: 500;
    font-size: 1rem;
}

.translation-date {
    color: #999;
    font-size: 0.9rem;
    text-align: right;
    min-width: 100px;
}

.no-translations {
    text-align: center;
    padding: 3rem;
    color: #999;
}

.no-translations a {
    color: #667eea;
    text-decoration: none;
    font-weight: 600;
}

.no-translations a:hover {
    text-decoration: underline;
}

/* Footer */
.footer {
    background-color: #333;
    color: white;
    padding: 3rem 2rem 1.5rem;
    margin-top: 5rem;
}

.footer-content {
    display: grid;
    grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
    gap: 2rem;
    max-width: 1200px;
    margin: 0 auto 2rem;
}

.footer-section h4 {
    font-weight: 700;
    margin-bottom: 1rem;
}

.footer-section p,
.footer-section ul {
    color: #ccc;
}

.footer-section ul {
    list-style: none;
    padding: 0;
    margin: 0;
}

.footer-section li {
    margin-bottom: 0.75rem;
}

.footer-section a {
    color: #ccc;
    text-decoration: none;
    transition: color 0.3s ease;
}

.footer-section a:hover {
    color: white;
}

.footer-bottom {
    text-align: center;
    border-top: 1px solid #555;
    padding-top: 2rem;
    color: #ccc;
}

/* Responsive */
@media (max-width: 768px) {
    .dashboard-container {
        padding: 1rem;
    }

    .dashboard-header {
        padding: 2rem;
    }

    .welcome-section h1 {
        font-size: 1.75rem;
    }

    .translation-item {
        grid-template-columns: 1fr;
        gap: 1rem;
    }

    .translation-date {
        text-align: left;
    }
}
```

---

## Summary

You now have all the files needed for the home screen. Next steps:

1. **Create a new branch** (if not already created):
   ```bash
   git checkout -b home-screen
   ```

2. **Create/update these files** with the code above:
   - `Controllers/HomeController.cs`
   - `Views/Home/Index.cshtml`
   - `Views/Home/Dashboard.cshtml`
   - `Views/Shared/_Layout.cshtml`
   - `wwwroot/css/home.css`
   - `wwwroot/css/dashboard.css`

3. **Commit and push**:
   ```bash
   git add .
   git commit -m "Build home page UI with navigation, hero section, features, and dashboard"
   git push origin home-screen
   ```

4. **Test locally** by pressing F5 and visiting `https://localhost:5001`

Let me know once you've created the branch and files! 🚀
