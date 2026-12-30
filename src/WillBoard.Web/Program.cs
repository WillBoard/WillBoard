using System;
using System.IO;
using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using WillBoard.Application;
using WillBoard.Core.Interfaces.Services;
using WillBoard.Core.Managers;
using WillBoard.Core.Services;
using WillBoard.Infrastructure;
using WillBoard.Infrastructure.Services.Instance;
using WillBoard.Infrastructure.TypeHandlers;
using WillBoard.Web.Extensions;
using WillBoard.Web.Middlewares;
using WillBoard.Web.Services;

namespace WillBoard.Web
{
    public class Program
    {
        public static void Main(string[] argumentArray)
        {
            try
            {
                SqlMapper.AddTypeHandler(new GuidTypeHandler());
                SqlMapper.RemoveTypeMap(typeof(Guid));
                SqlMapper.RemoveTypeMap(typeof(Guid?));
                SqlMapper.AddTypeHandler(new UInt128TypeHandler());
                SqlMapper.AddTypeHandler(new StringArrayTypeHandler());
                SqlMapper.AddTypeHandler(new UInt32ArrayTypeHandler());
                SqlMapper.AddTypeHandler(new UInt128ArrayTypeHandler());
                SqlMapper.AddTypeHandler(new CssThemeArrayTypeHandler());
                SqlMapper.AddTypeHandler(new MarkupCustomArrayTypeHandler());
                SqlMapper.AddTypeHandler(new BlockListArrayTypeHandler());

                var webApplicationOptions = new WebApplicationOptions()
                {
                    Args = argumentArray,
                    ContentRootPath = Directory.GetCurrentDirectory(),
                    WebRootPath = "wwwroot"
                };
                var webApplicationBuilder = WebApplication.CreateEmptyBuilder(webApplicationOptions);

                webApplicationBuilder.WebHost.UseKestrel(options =>
                {
                    options.AddServerHeader = false;
                    options.UseSystemd();
                });

                var _configurationService = new InstanceConfigurationService(webApplicationBuilder.Environment);

                webApplicationBuilder.Services.AddSingleton<IConfigurationService>(_configurationService);

                webApplicationBuilder.Services.AddLogging(builder =>
                {
                    builder.ClearProviders();

                    builder.AddJsonConsole(options =>
                    {
                        options.IncludeScopes = false;
                        options.UseUtcTimestamp = true;
                        options.JsonWriterOptions = new JsonWriterOptions
                        {
                            Indented = true,
                        };
                    });

                    builder.SetMinimumLevel(_configurationService.Configuration.Logger.Level);

                    foreach (var filter in _configurationService.Configuration.Logger.FilterCollection)
                    {
                        builder.AddFilter(filter.Key, filter.Value);
                    }
                });

                webApplicationBuilder.Services.AddTransient<MarkupService>();

                webApplicationBuilder.Services.AddScoped<IpManager>();
                webApplicationBuilder.Services.AddScoped<AccountManager>();
                webApplicationBuilder.Services.AddScoped<BoardManager>();

                webApplicationBuilder.Services.AddInfrastructure(_configurationService);

                webApplicationBuilder.Services.AddApplication();

                webApplicationBuilder.Services.AddSingleton<ApiService>();
                webApplicationBuilder.Services.AddScoped<ViewService>();
                webApplicationBuilder.Services.AddScoped<ErrorService>();
                webApplicationBuilder.Services.AddScoped<AuthenticationService>();
                webApplicationBuilder.Services.AddScoped<BoardAccessService>();
                webApplicationBuilder.Services.AddScoped<ViewModelManager>();

                webApplicationBuilder.Services.AddRouting();
                webApplicationBuilder.Services.Configure<RouteOptions>(options => options.AddRouteConstraints());
                webApplicationBuilder.Services.Configure<ForwardedHeadersOptions>(options =>
                {
                    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
                });

                var webApplication = webApplicationBuilder.Build();

                webApplication.UseForwardedHeaders();

                if (webApplication.Environment.IsDevelopment() == true)
                {
                    webApplication.UseDeveloperExceptionPage();
                    webApplication.UseStatusCodePages();
                }
                else
                {
                    webApplication.UseMiddleware<ExceptionHandlerMiddleware>();
                    webApplication.UseMiddleware<StatusCodeHandlerMiddleware>();
                }

                var contentTypeProvider = new FileExtensionContentTypeProvider();
                contentTypeProvider.Mappings[".flac"] = "audio/flac";

                webApplication.UseStaticFiles(new StaticFileOptions
                {
                    ContentTypeProvider = contentTypeProvider
                });

                webApplication.UseMiddleware<IpNumberMiddleware>();

                Routings.System.Presentation.ViewRouting.Register(webApplication);
                Routings.System.Identification.ViewRouting.Register(webApplication);
                Routings.System.Administration.ViewRouting.Register(webApplication);

                Routings.Board.Presentation.ApiRouting.Register(webApplication);
                Routings.Board.Presentation.ViewRouting.Register(webApplication);
                Routings.Board.Administration.ViewRouting.Register(webApplication);
                Routings.Board.Inspection.ApiRouting.Register(webApplication);
                Routings.Board.Inspection.ViewRouting.Register(webApplication);

                webApplication.Run();
            }
            catch (Exception exception)
            {
                throw new Exception("Host terminated unexpectedly.", exception);
            }
        }
    }
}
