using MarquitoUtils.Main.Common.Tools;
using MarquitoUtils.Main.Files.Services;
using MarquitoUtils.Main.Sql.Context;
using MarquitoUtils.Main.Sql.Entities;
using MarquitoUtils.Main.Sql.Entities.History;
using MarquitoUtils.Main.Sql.Entities.Translations;
using MarquitoUtils.Main.Sql.Entities.UserTracking;
using MarquitoUtils.Main.Sql.Services;
using MarquitoUtils.Main.Translate.Services;
using MarquitoUtils.Web.React.Extensions;
using MarquitoUtils.Web.React.Filters;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace MarquitoUtils.Web.React.Startup
{
    /// <summary>
    /// Provides the base startup configuration for a web application using the specified database context.
    /// </summary>
    /// <typeparam name="DBContext">The database context type used by the application.</typeparam>
    public abstract class DefaultStartup<DBContext>
        where DBContext : DefaultDbContext
    {
        /// <summary>
        /// Gets the file service used for managing files in the application.
        /// </summary>
        private IFileService FileService { get; } = new FileService();
        /// <summary>
        /// Gets or sets the entity service.
        /// </summary>
        private IEntityService EntityService { get; set; }
        /// <summary>
        /// Gets or sets the SQL script service used for executing SQL scripts in the application.
        /// </summary>
        private ISqlScriptService SqlScriptService { get; set; }

        /// <summary>
        /// Configures and runs the web application.
        /// </summary>
        /// <param name="builder">The builder used to configure and build the web application.</param>
        public DefaultStartup(WebApplicationBuilder builder)
        {
            // Configure the database context and initialize the entity and SQL script services.
            this.ConfigureDatabaseContext();

            // Add service defaults & Aspire client integrations.
            builder.AddServiceDefaults();

            // Configure services for the application.
            this.ConfigureServices(builder.Services);

            // Build the web application and run it.
            WebApplication app = builder.Build();

            this.Configure(app);

            app.Run();
        }

        /// <summary>
        /// Configures application-specific services.
        /// </summary>
        /// <param name="services">The service collection used to register custom services.</param>
        protected abstract void ConfigureCustomServices(IServiceCollection services);

        /// <summary>
        /// Registers the application services.
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        private void ConfigureServices(IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddDistributedMemoryCache();
            services.AddDataProtection();
            services.AddSession();

            services.AddControllers(options =>
            {
                options.Filters.Add<WebDataFilter>();
            });

            // Add logging
            services.AddLogging();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            services.AddOpenApi();

            services.AddSingleton(this.EntityService);

            this.ConfigureTranslations(services);

            this.ConfigureCustomServices(services);
        }

        /// <summary>
        /// Configures the HTTP request pipeline and endpoint routing.
        /// </summary>
        /// <param name="app">The web application whose request pipeline is configured.</param>
        private void Configure(WebApplication app)
        {
            app.UseExceptionHandler();

            app.UseSession();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.MapDefaultEndpoints();

            app.UseFileServer();

            app.UseRouting();

            app.UseEndpoints(endpoint =>
            {
                endpoint.MapControllers();
            });
        }

        #region Database

        /// <summary>
        /// Manage database
        /// </summary>
        private void ConfigureDatabaseContext()
        {
            DatabaseConfiguration databaseConfiguration =
                this.FileService.GetDefaultDatabaseConfiguration();

            // Init entity service
            this.EntityService = new EntityService()
            {
                // Init startup db context
                DbContext = DefaultDbContext
                .GetDbContext<DBContext>(databaseConfiguration),
            };

            // Init sql script service
            this.SqlScriptService = new SqlScriptService(databaseConfiguration)
            {
                EntityService = this.EntityService,
            };

            // Execute scripts
            this.ManageSqlScripts();
        }

        /// <summary>
        /// Manage sql scripts
        /// </summary>
        private void ManageSqlScripts()
        {
            // If script_history table not found, we need to create it
            if (!this.SqlScriptService.CheckIfTableExist<ScriptHistory>())
            {
                // Get script for save all sql files executed and execute it
                this.SqlScriptService.ExecuteEntitySqlScript<ScriptHistory>(false);
            }
            // Get script for translations and execute it
            this.SqlScriptService.ExecuteEntitySqlScript<TranslationField>();
            this.SqlScriptService.ExecuteEntitySqlScript<Translation>();
            // Get script for user track history and execute it
            this.SqlScriptService.ExecuteEntitySqlScript<UserTrackHistory>();
            // Execute all entities scripts
            typeof(DBContext).GetProperties()
                .Where(prop => prop.PropertyType.IsGenericDbSetType())
                .Select(prop => prop.PropertyType.GenericTypeArguments[0])
                .Where(entityType =>
                {
                    return !entityType.Assembly.Equals(typeof(ScriptHistory).Assembly);
                })
                .ForEach(entityType => this.SqlScriptService.ExecuteEntitySqlScript(entityType));
            // Flush eventual data
            this.SqlScriptService.EntityService.FlushData(out Exception exception);
        }

        #endregion Database

        /// <summary>
        /// Loads translations from the configured resource file and registers the translation service as a singleton.
        /// </summary>
        /// <param name="services">The service collection in which to register the translation service.</param>
        private void ConfigureTranslations(IServiceCollection services)
        {
            ITranslateService translateService = new TranslateService();

            List<Main.Translate.Entities.Translation> translations = translateService
                .GetTranslations(Properties.Resources.TranslateFilePath, Assembly.GetEntryAssembly());

            translateService = new TranslateService(translations);

            services.AddSingleton(translateService);
        }
    }
}
