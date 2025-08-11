using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AuthenticationModule.Helpers;
using AuthenticationModule.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Swashbuckle.AspNetCore.Swagger;

namespace AuthenticationModule
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            System.Console.WriteLine($"ConnectionString {configuration}");

        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors();
            services.AddHttpClient();
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
            services.AddLocalization(options => options.ResourcesPath = "Resources");
            services.AddMvc(options => {
                var F = services.BuildServiceProvider().GetService<IStringLocalizerFactory>();
                var L = F.Create("ModelBindingMessages", "AuthenticationModule");
                options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(
                    (x) => L["One or more validation errors occurred."]);
            })
                .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
                .AddDataAnnotationsLocalization();
            System.Console.WriteLine($"ConnectionString {Environment.GetEnvironmentVariable("ConnectionString_AuthenticationDb")}");
            System.Console.WriteLine($"DispatchSecret {Environment.GetEnvironmentVariable("DispatchSecret")}");
            
            string secret = Environment.GetEnvironmentVariable("DispatchSecret");

if (string.IsNullOrEmpty(secret))
{
    var appSettingsSection = Configuration.GetSection("AppSettings");
    services.Configure<AppSettings>(appSettingsSection);
    var appSettings = appSettingsSection.Get<AppSettings>();
    secret = appSettings?.Secret;

    if (string.IsNullOrEmpty(secret))
    {
        throw new Exception("Secret not found in environment variables or appsettings.json");
    }
}

            if (secret == null || secret == "") {
                var appSettingsSection = Configuration.GetSection("AppSettings");
                services.Configure<AppSettings>(appSettingsSection);
                var appSettings = appSettingsSection.Get<AppSettings>();
                secret = appSettings.Secret;
            }
            var key = Encoding.ASCII.GetBytes(secret);
            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.RequireHttpsMetadata = false;
                x.SaveToken = true;
                x.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false
                };
            });

            // configure DI for application services
            services.AddDbContextPool<AppDbContext>(
                //options => options.UseSqlServer(Configuration.GetConnectionString("AuthenticationDB"))
                options => options.UseSqlServer(Environment.GetEnvironmentVariable("ConnectionString_AuthenticationDb"))
            );
            services.AddScoped<IUserRepository, SQLUserRepository>();
            services.AddScoped<IQuestionRepository, SQLQuestionRepository>();
            services.AddScoped<IChangeRepository, SQLChangeRepository>();
            services.AddScoped<IDeleteRequestRepository, SQLDeleteRequestRepository>();
            services.AddScoped<IReactivateRepository, SQLReactivateRepository>();
            services.AddScoped<IContactRepository, SQLContactRepository>();
            services.AddScoped<IAdminContactRepository, SQLAdminContanctRepository>();
            services.AddScoped<IForgottenPasswordRequestRepository, SQLForgottenPasswordRequestRepository>();
            services.AddScoped<IPermissionRepository, SQLPermissionRepository>();
            services.AddScoped<IRoleRepository, SQLRoleRepository>();
            services.AddScoped<IAssignedPermissionRepository, SQLAssignedPermissionRepository>();
            services.AddScoped<IRemovedPermissionRepository, SQLRemovedPermissionRepository>();
            services.AddScoped<IDefinedPermissionRepository, SQLDefinedPermissionRepository>();
            services.AddScoped<IIPHistoryRepository, SQLIPHistoryRepository>();
            services.AddScoped<IDeviceIdentificationRepository, SQLDeviceIdentificationRepository>();
            services.AddScoped<ILocationThresholdRepository, SQLLocationThresholdRepository>();
            
            // Add new services for notification handling
            services.AddScoped<IConnectionService, ConnectionService>();
            // services.AddScoped<IFirebaseService, FirebaseService>();
            // services.AddScoped<INotificationService, NotificationService>();
            //services.AddHttpContextAccessor();
            //services.TryAddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info { Title = "AuthenticationModule API", Version = "v1"});
                c.AddSecurityDefinition("Bearer", new ApiKeyScheme
                {
                    In = "header",
                    Description = "Please enter into field the word 'Bearer' following by space and JWT",
                    Name = "Authorization",
                    Type = "apiKey"
                });
                c.AddSecurityRequirement(new Dictionary<string, IEnumerable<string>> {
                    { "Bearer", Enumerable.Empty<string>() },
                });
            });

            JsonConvert.DefaultSettings = () => new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            System.Console.WriteLine($"Env:  {env}");
            
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseCors(x => x
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());


            var supportedCultures = new[]
            {
                new CultureInfo("en-Us"),
                new CultureInfo("ar"),
            };

            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en-Us"),
                // Formatting numbers, dates, etc.
                SupportedCultures = supportedCultures,
                // UI strings that we have localized.
                SupportedUICultures = supportedCultures
            });

            app.UseAuthentication();
            app.UseHttpsRedirection();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "AuthenticationModule API V1");
                //c.RoutePrefix = string.Empty;
            });
            app.UseMvcWithDefaultRoute();
        }
    }
}
