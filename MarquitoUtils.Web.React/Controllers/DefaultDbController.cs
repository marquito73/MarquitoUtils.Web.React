using MarquitoUtils.Main.Sql.Context;
using MarquitoUtils.Main.Sql.Services;
using MarquitoUtils.Main.Translate.Services;
using Microsoft.Extensions.Logging;

namespace MarquitoUtils.Web.React.Controllers
{
    /// <summary>
    /// The default controller for the application. This controller provides basic functionality for handling requests and responses, as well as access to the entity service and translate service.
    /// </summary>
    /// <typeparam name="DBContext">The type of the database context.</typeparam>
    public class DefaultDbController<DBContext> : DefaultController
        where DBContext : DefaultDbContext
    {
        /// <summary>
        /// The entity service
        /// </summary>
        protected IEntityService EntityService { get; set; }

        /// <summary>
        /// Initializes a new instance of the controller.
        /// </summary>
        /// <param name="logger">The logger used to log controller activity.</param>
        /// <param name="entityService">The service used to access entities.</param>
        /// <param name="translateService">The service used to translate text.</param>
        public DefaultDbController(ILogger<DefaultDbController<DBContext>> logger, IEntityService entityService, ITranslateService translateService)
            : base(logger, translateService)
        {
            this.EntityService = entityService;
        }
    }
}
