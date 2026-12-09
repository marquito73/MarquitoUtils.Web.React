using MarquitoUtils.Main.Common.Tools;

namespace MarquitoUtils.Web.React.Tools
{
    /// <summary>
    /// Provides web-related utility methods.
    /// </summary>
    public class WebUtils : Utils
    {

        /// <summary>
        /// Get the correct fetch root url
        /// </summary>
        /// <param name="rootUrl">The root url</param>
        /// <returns>The correct fetch root url</returns>
        public static string GetCorrectFecthRootUrl(string rootUrl)
        {
            if (rootUrl.Contains("localhost:"))
            {
                if (rootUrl.Contains("/"))
                {
                    rootUrl = rootUrl.Substring(rootUrl.IndexOf("/"));
                }
                else
                {
                    rootUrl = "";
                }
            }

            return rootUrl;
        }
    }
}
