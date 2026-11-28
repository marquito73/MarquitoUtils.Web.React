using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace MarquitoUtils.Web.React.Tools
{
    public class LanguageUtils : Main.Translate.Tools.LanguageUtils
    {
        /// <summary>
        /// Get the current language from the web context
        /// </summary>
        /// <param name="webContext">The web context</param>
        /// <returns>The current language from the web context</returns>
        public static string GetLanguage(HttpContext webContext)
        {
            return webContext.Request.Headers["Accept-Language"].ToString().Split(";")
                .FirstOrDefault()?.Split(",").FirstOrDefault();
        }

        /// <summary>
        /// Get the current culture from the web context
        /// </summary>
        /// <param name="webContext">The web context</param>
        /// <returns>The current culture from the web context</returns>
        public static CultureInfo GetCultureLanguage(HttpContext webContext)
        {
            return CultureInfo.GetCultureInfo(GetLanguage(webContext));
        }
    }
}
