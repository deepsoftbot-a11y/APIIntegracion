using AppAPITecnipesaConnect;
using Swashbuckle.Application;
using System;
using System.IO;
using System.Reflection;
using System.Web.Http;
using WebActivatorEx;

[assembly: PreApplicationStartMethod(typeof(SwaggerConfig), "Register")]

namespace AppAPITecnipesaConnect
{
    public class SwaggerConfig
    {
        public static void Register()
        {
            var thisAssembly = typeof(SwaggerConfig).Assembly;

            GlobalConfiguration.Configuration
                .EnableSwagger(c =>
                    {
                        c.SingleApiVersion("v1", "API de Tecnipesa Connect")
                            .Description("Versión 1.0.10");

                        c.IncludeXmlComments(GetXmlCommentsPath());
                        c.DescribeAllEnumsAsStrings();
                    })
                .EnableSwaggerUi(c =>
                    {
                        c.DocumentTitle("API de Tecnipesa Connect");
                        c.EnableApiKeySupport("Authorization", "header");
                    });
        }

        private static string GetXmlCommentsPath()
        {
            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var commentsFileName = Assembly.GetExecutingAssembly().GetName().Name + ".XML";
            var commentsFile = Path.Combine(basePath, "bin", commentsFileName);
            return commentsFile;
        }
    }
}
