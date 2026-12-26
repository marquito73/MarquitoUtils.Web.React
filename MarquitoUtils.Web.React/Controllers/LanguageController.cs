using MarquitoUtils.Main.Translate.Services;
using MarquitoUtils.Web.React.Tools;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace MarquitoUtils.Web.React.Controllers
{
    /// <summary>
    /// A controller that handles language-related requests. This controller provides an endpoint for changing the current language of the application, which is stored in the session. It inherits from <see cref="DefaultController"/> to leverage common functionality such as logging and translation services.
    /// </summary>
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public sealed class LanguageController : DefaultController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LanguageController"/> class with the specified logger and translate service.
        /// </summary>
        /// <param name="logger">The logger to use for logging messages.</param>
        /// <param name="translateService">The translate service to use for translation operations.</param>
        public LanguageController(ILogger<DefaultController> logger, ITranslateService translateService)
            : base(logger, translateService)
        {
        }

        /// <summary>
        /// Changes the current language of the application. This method updates the session value for the current language and returns a JSON result indicating success. The client may need to reload the page to apply the new language setting.
        /// </summary>
        /// <param name="newLanguage">The new language to set for the application.</param>
        /// <returns>A JSON result indicating the success of the operation.</returns>
        [HttpPost]
        [Route(nameof(ChangeLanguage))]
        public JsonResult ChangeLanguage(string newLanguage)
        {
            this.WebDataEngine.SetSessionValue("CURRENT_LANGUAGE", LanguageUtils.GetCultureLanguage(newLanguage));

            return this.GetSuccessJsonResult("", "", new
            {
                Reload = true,
            });
        }
    }
}
