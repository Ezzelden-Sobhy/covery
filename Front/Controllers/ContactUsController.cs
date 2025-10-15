using Application.Service.Interface;
using Application.ViewModels.Feedbacks;
using Microsoft.AspNetCore.Mvc;
using reCAPTCHA.AspNetCore;

namespace Front.Controllers
{
    public class ContactUsController : Controller
    {
        private readonly IBlockService _blockService;
        private readonly IConfigurationService _configurationService;
        private readonly IFeedbackService _feedbackService;

        private readonly IRecaptchaService _recaptcha;

        public ContactUsController(IConfigurationService configurationService, IRecaptchaService recaptcha, IFeedbackService feedbackService)
        {
            _configurationService = configurationService;
            _recaptcha = recaptcha;
            _feedbackService = feedbackService;
        }
        public async Task<IActionResult> Index(string language)
        {
            var configurations = await _configurationService.GetConfigurationWebAsync(language);
            return View(configurations);
        }
        
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactForm(string language, FeedbackDTO feedbackDto)
        {
            var recaptcha = await _recaptcha.Validate(Request);
            if (!recaptcha.success || recaptcha.score < 0.9)
                return Json(new { status = "failed", message = language == "ar" ? "هناك خطأ ما!" : "Something went wrong!" });


            if (ModelState.IsValid)
            {
                var result = await _feedbackService.AddAsync(feedbackDto, language);
                if (result)
                {
                    return Json(new { status = "success" });
                }
            }

            return Json(new { status = "failed", message = language == "ar" ? "هناك خطأ ما!" : "Something went wrong!" });

        }
    }
}
