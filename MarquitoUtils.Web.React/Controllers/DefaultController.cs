using MarquitoUtils.Main.Sql.Context;
using MarquitoUtils.Main.Sql.Services;
using MarquitoUtils.Main.Translate.Services;
using MarquitoUtils.Web.React.Entities.JSON;
using MarquitoUtils.Web.React.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Text.Json;
using static MarquitoUtils.Main.Translate.Enums.Language.EnumLang;

namespace MarquitoUtils.Web.React.Controllers
{
    /// <summary>
    /// The default controller for the application. This controller provides basic functionality for handling requests and responses, as well as access to the entity service and translate service.
    /// </summary>
    /// <typeparam name="DBContext">The type of the database context.</typeparam>
    public abstract class DefaultController<DBContext> : ControllerBase, IDefaultController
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
        /// The web data engine used to handle form data and files in the controller.
        /// </summary>
        public WebDataEngine WebDataEngine { get; set; }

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

        protected JsonResult GetSuccessJsonResult(string resultMessage = "", string resultTitle = "", object content = null)
        {
            JsonResultContent result = new JsonResultContent()
            {
                State = Enums.JSON.EnumJsonResponseState.Success.ToString().ToLower(),
                Title = resultTitle,
                Message = resultMessage,
                Data = content,
            };

            return this.GetJsonResult(result, 200);
        }

        protected JsonResult GetErrorJsonResult(string resultMessage = "", string resultTitle = "", object content = null, int statusCode = StatusCodes.Status400BadRequest)
        {
            JsonResultContent result = new JsonResultContent()
            {
                State = Enums.JSON.EnumJsonResponseState.Error.ToString().ToLower(),
                Title = resultTitle,
                Message = resultMessage,
                Data = content,
            };

            return this.GetJsonResult(result, statusCode);
        }

        /// <summary>
        /// Get JSON content result
        /// </summary>
        /// <param name="result">The content</param>
        /// <param name="statusCode">The HTTP satus code</param>
        /// <returns>JSON content result</returns>
        private JsonResult GetJsonResult(JsonResultContent result, int statusCode)
        {
            return new JsonResult(result, new JsonSerializerOptions()
            {
                PropertyNamingPolicy = null,
            })
            {
                StatusCode = statusCode,
            };
        }

        #region Redirection

        /// <summary>
        /// Get redirect result
        /// </summary>
        /// <param name="redirectUrl">The url</param>
        /// <returns>Redirect result</returns>
        protected JsonResult GetRedirectResult(string url)
        {
            JsonResultContent result = new JsonResultContent()
            {
                State = Enums.JSON.EnumJsonResponseState.Success.ToString().ToLower(),
                Data = url,
            };

            return this.GetJsonResult(result, 200);
        }

        #endregion Redirection
    }
}
