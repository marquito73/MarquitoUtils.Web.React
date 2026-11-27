using MarquitoUtils.Main.Sql.Context;
using MarquitoUtils.Main.Sql.Services;
using MarquitoUtils.Main.Translate.Services;
using MarquitoUtils.Main.Translate.Tools;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Globalization;
using static MarquitoUtils.Main.Translate.Enums.Language.EnumLang;

namespace MarquitoUtils.Web.React.Controllers
{
    /// <summary>
    /// The default controller for the application. This controller provides basic functionality for handling requests and responses, as well as access to the entity service and translate service.
    /// </summary>
    /// <typeparam name="DBContext">The type of the database context.</typeparam>
    public abstract class DefaultController<DBContext> : ControllerBase
        where DBContext : DefaultDbContext
    {
        /// <summary>
        /// The logger used to log controller activity
        /// </summary>
        protected ILogger<DefaultController<DBContext>> Logger { get; set; }
        /// <summary>
        /// The entity service
        /// </summary>
        protected IEntityService EntityService { get; set; }
        /// <summary>
        /// The translate service
        /// </summary>
        protected ITranslateService TranslateService { get; set; }

        /// <summary>
        /// Initializes a new instance of the controller.
        /// </summary>
        /// <param name="logger">The logger used to log controller activity.</param>
        /// <param name="entityService">The service used to access entities.</param>
        /// <param name="translateService">The service used to translate text.</param>
        public DefaultController(ILogger<DefaultController<DBContext>> logger, IEntityService entityService, ITranslateService translateService)
        {
            this.Logger = logger;
            this.EntityService = entityService;
            this.TranslateService = translateService;
        }

        /// <summary>
        /// Get current language
        /// </summary>
        /// <returns>The current language</returns>
        protected LanguageType GetCurrentLanguage()
        {
            return LanguageUtils.GetLanguage(CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Get translation for a class and a translation key
        /// </summary>
        /// <typeparam name="T">The class need the translation</typeparam>
        /// <param name="translationKey">The translation key for translate</param>
        /// <returns>The translation</returns>
        protected string GetTranslation<T>(string translationKey)
        {
            return this.TranslateService.GetTranslation<T>(translationKey, this.GetCurrentLanguage());
        }
    }
}
