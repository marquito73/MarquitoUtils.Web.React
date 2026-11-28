using MarquitoUtils.Main.Common.Entities.Param;
using MarquitoUtils.Main.Common.Tools;
using MarquitoUtils.Web.React.Controllers;
using MarquitoUtils.Web.React.Tools;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MarquitoUtils.Web.React.Filters
{
    /// <summary>
    /// A filter that provides a web data engine for controllers that implement the <see cref="IDefaultController"/> interface. 
    /// This filter is responsible for initializing the <see cref="IDefaultController.WebDataEngine"/> property of the controller with the appropriate data from the HTTP context, including form parameters and files.
    /// </summary>
    public class WebDataFilter : IActionFilter
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="WebDataFilter"/> class.
        /// </summary>
        public WebDataFilter()
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            if (context.Controller is IDefaultController controller)
            {
                controller.WebDataEngine = this.GetWebDataEngine(context.HttpContext);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {

        }

        /// <summary>
        /// Gets the web data engine for the specified HTTP context. This method extracts form parameters and files from the HTTP request and initializes a new instance of the <see cref="WebDataEngine"/> class with this data.
        /// </summary>
        /// <param name="httpContext">The HTTP context.</param>
        /// <returns>The initialized <see cref="WebDataEngine"/> instance.</returns>
        protected WebDataEngine GetWebDataEngine(HttpContext httpContext)
        {
            WebDataEngine webDataEngine = new WebDataEngine(httpContext);

            if (httpContext.Request.HasFormContentType && Utils.IsNotNull(httpContext.Request.Form))
            {
                // Get files if we have it
                if (Utils.IsNotEmpty(httpContext.Request.Form.Files))
                {
                    webDataEngine.Files = httpContext.Request.Form.Files.ToList();
                }
                // Get form data if we have it
                httpContext.Request.Form.Where(formData => formData.Key == "form").Select(formData => formData.Value)
                    .ToList().ForEach(formData =>
                    {
                        webDataEngine.FormParameters = Utils.GetDeserializedObject<Dictionary<string, object>>(formData)
                            .Select(parameter =>
                            {
                                return new Parameter(parameter.Key, parameter.Value);
                            }).ToList();
                    });
                // Get request data if we have it
                httpContext.Request.Form.Where(formData => formData.Key == "parameters").Select(formData => formData.Value)
                    .ToList().ForEach(formData =>
                    {
                        webDataEngine.RequestParameters = Utils.GetDeserializedObject<Dictionary<string, object>>(formData)
                            .Select(parameter =>
                            {
                                return new Parameter(parameter.Key, parameter.Value);
                            }).ToList();
                    });
            }

            return webDataEngine;
        }
    }
}
