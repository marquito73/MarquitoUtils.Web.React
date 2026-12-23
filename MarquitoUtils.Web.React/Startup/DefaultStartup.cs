using MarquitoUtils.Main.Translate.Services;
using MarquitoUtils.Web.React.Extensions;
using MarquitoUtils.Web.React.Filters;
using MarquitoUtils.Web.React.Session;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Reflection;

namespace MarquitoUtils.Web.React.Startup
{
    /// <summary>
    /// Provides the base startup configuration for a web application.
    /// </summary>
    public abstract class DefaultStartup
    {
        /// <summary>
        /// Configures and runs the web application.
        /// </summary>
        /// <param name="builder">The builder used to configure and build the web application.</param>
        /// <param name="useDatabase">Indicates whether to use the database.</param>
        public DefaultStartup(WebApplicationBuilder builder, bool useDatabase = false)
        {
            // Add service defaults & Aspire client integrations.
            builder.AddServiceDefaults();

            if (useDatabase)
            {
                // Configure the database context and initialize the entity and SQL script services.
                this.ConfigureDatabaseContext(builder.Services);
            }

            // Configure services for the application.
            this.ConfigureServices(builder.Services);

            // Build the web application and run it.
            WebApplication app = builder.Build();

            this.Configure(app);

            app.Run();
        }

        #region Services

        /// <summary>
        /// Manage database
        /// </summary>
        /// <param name="services">The service collection to configure.</param>
        protected virtual void ConfigureDatabaseContext(IServiceCollection services)
        {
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

            this.ConfigureTranslations(services);
            this.ConfigureSession(services);

            this.ConfigureCustomServices(services);
        }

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

        private void ConfigureSession(IServiceCollection services)
        {
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
            {
                options.Cookie.Name = ".WattCRM.Session";
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
                options.Events.OnRedirectToLogin = async context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsJsonAsync(new { State = "session-expired", Title = "", Message = "Session expirée.", Data = (string?)null },
                        new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = null });
                };
            });
            services.AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
                .Configure<IDistributedCache>((options, cache) => options.SessionStore = new SessionTicketStore(cache));
            services.AddAuthorization(options =>
                options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        }

        #endregion Services

        /// <summary>
        /// Configures the HTTP request pipeline and endpoint routing.
        /// </summary>
        /// <param name="app">The web application whose request pipeline is configured.</param>
        private void Configure(WebApplication app)
        {
            app.UseExceptionHandler();

            app.UseSession();

            app.UseFileServer();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.MapDefaultEndpoints();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoint =>
            {
                endpoint.MapControllers();
            });
        }
    }
}
