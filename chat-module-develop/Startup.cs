using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ChatModule.Hubs;
using ChatModule.Models;
using ChatModule.Helpers;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Swagger;
using System.Security.Claims;

namespace ChatModule
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors();
            services.AddHttpClient();
            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_2);
            System.Console.WriteLine($"ConnectionString {Environment.GetEnvironmentVariable("ConnectionString_AuthenticationDb")}");
            System.Console.WriteLine($"DispatchSecret {Environment.GetEnvironmentVariable("DispatchSecret")}");
            System.Console.WriteLine($"AuthModuleExternalPort {Environment.GetEnvironmentVariable("AuthModuleExternalPort")}");

            string secret = Environment.GetEnvironmentVariable("DispatchSecret");
            if (secret == null || secret == "")
            {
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
                x.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        // If the request is for our hub...
                        var path = context.HttpContext.Request.Path;
                        if (!string.IsNullOrEmpty(accessToken) &&
                            (path.StartsWithSegments("/chatHub")))
                        {
                            // Read the token out of the query string
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            // configure DI for application services
            services.AddDbContextPool<AppDbContext>(
                options => options.UseSqlServer(Environment.GetEnvironmentVariable("ConnectionString_AuthenticationDb"))
            );

            services.AddScoped<IConnectionRepository, SQLConnectionRepository>();
            services.AddScoped<IGroupRepository, SQLGroupRepository>();
            services.AddScoped<IMemberRepository, SQLMemberRepository>();
            services.AddScoped<IChatRepository, SQLChatRepository>();
            services.AddScoped<IMyMessageRepository, SQLMyMessageRepository>();
            services.AddScoped<IMessageTrackerRepository, SQLMessageTrackerRepository>();
            services.AddScoped<ISeenMessgeRepository, SQLSeenMessageRepository>();
            services.AddScoped<ILocationRepository, SQLLocationRepository>();
            services.AddScoped<ILeaveGroupRepository, SQLLeaveGroupRepository>();
            services.AddScoped<IDeletedMessageRepository, SQLDeletedMessageRepository>();
            services.AddScoped<IRequestLogRepository, SQLRequestLogRepository>();
            services.AddScoped<IActivityRepository, SQLActivityRepository>();

            services.AddSignalR();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info { Title = "ChatModule API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new ApiKeyScheme{
                    In = "header",
                    Description = "Please enter into field the word 'Bearer' following by space and JWT",
                    Name = "Authorization",
                    Type = "apiKey"
                });
                c.AddSecurityRequirement(new Dictionary<string, IEnumerable<string>> {
                    { "Bearer", Enumerable.Empty<string>() },
                });
            });

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseCors(builder => {
                builder.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed(_ => true).AllowCredentials();
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseAuthentication();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "ChatModule API V1");
            });

            
            app.UseMvcWithDefaultRoute();

            //app.UseCors(builder =>
            //{
            //    builder.WithOrigins("http://127.0.0.1") //Source
            //        .AllowAnyHeader()
            //        .WithMethods("GET", "POST")
            //        .AllowCredentials();
            //});

            app.UseSignalR(routes =>
            {
                routes.MapHub<ChatHub>("/chatHub");
            });
        }
    }
}