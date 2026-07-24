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