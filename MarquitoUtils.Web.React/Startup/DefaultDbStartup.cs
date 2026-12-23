using MarquitoUtils.Main.Files.Services;
using MarquitoUtils.Main.Sql.Context;
using MarquitoUtils.Main.Sql.Entities;
using MarquitoUtils.Main.Sql.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MarquitoUtils.Web.React.Startup
{
    /// <summary>
    /// Provides the base startup configuration for a web application using the specified database context.
    /// </summary>
    /// <typeparam name="DBContext">The database context type used by the application.</typeparam>
    public abstract class DefaultDbStartup<DBContext> : DefaultStartup where DBContext : DefaultDbContext
    {
        /// <summary>
        /// Gets the file service used for managing files in the application.
        /// </summary>
        private IFileService FileService { get; } = new FileService();

        /// <summary>
        /// Configures and runs the web application.
        /// </summary>
        /// <param name="builder">The builder used to configure and build the web application.</param>
        protected DefaultDbStartup(WebApplicationBuilder builder) : base(builder, true)
        {
        }

        #region Database

        /// <summary>
        /// Manage database
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        protected override void ConfigureDatabaseContext(IServiceCollection services)
        {
            // Get the default database configuration from the file service
            DatabaseConfiguration databaseConfiguration =
                this.FileService.GetDefaultDatabaseConfiguration();

            // Migrate with a separate context before handling requests.
            using (DBContext db = DefaultDbContext.GetDbContext<DBContext>(databaseConfiguration))
            {
                db.Database.Migrate();
            }

            RegisterDatabaseServices(services, databaseConfiguration);
        }

        /// <summary>
        /// Registers a separate database context and entity service for each scope.
        /// </summary>
        /// <param name="databaseConfiguration">The database configuration.</param>
        /// <param name="services">The service collection to configure.</param>
        private void RegisterDatabaseServices(IServiceCollection services, DatabaseConfiguration databaseConfiguration)
        {
            services.AddScoped(_ => DefaultDbContext.GetDbContext<DBContext>(databaseConfiguration));
            services.AddScoped<DefaultDbContext>(provider => provider.GetRequiredService<DBContext>());
            services.AddScoped<IEntityService, EntityService>();
        }

        #endregion Database
    }
}
