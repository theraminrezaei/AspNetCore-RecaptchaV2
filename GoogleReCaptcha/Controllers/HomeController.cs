using GoogleReCaptcha.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GoogleReCaptcha.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRecaptchaService _recaptchaService;

        private readonly RecaptchaOptions _options;

        public HomeController(IRecaptchaService recaptchaService, IOptions<RecaptchaOptions> options)
        {
            _recaptchaService = recaptchaService;
            _options = options.Value;
        }

        // Display form page
        [HttpGet]
        public IActionResult Index()
        {
            ViewData["SiteKey"] = _options.SiteKey;
            return View();
        }

        // Handle form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(string name, string gRecaptchaResponse)
        {
            ViewData["SiteKey"] = _options.SiteKey;

            var isHuman = await _recaptchaService.VerifyAsync(gRecaptchaResponse);
            if (!isHuman)
            {
                ModelState.AddModelError(string.Empty, "reCAPTCHA validation failed — please try again.");
                return View();
            }

            ViewBag.Message = $"Hello {name}, you have been successfully verified.";
            return View();
        }
    }
}