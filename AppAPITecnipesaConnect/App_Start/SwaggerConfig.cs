using System.Web.Http;
using WebActivatorEx;
using AppAPITecnipesaConnect;
using Swashbuckle.Application;
using System;
using System.IO;
using System.Reflection;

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
                            .Description("API para la gestión de productos y lecturas RFID")
                            .TermsOfService("Términos de servicio")
                            .Contact(cc => cc
                                .Name("Equipo de Desarrollo")
                                .Url("https://www.tecnipesa.com")
                                .Email("soporte@tecnipesa.com"))
                            .License(lc => lc
                                .Name("Licencia Propietaria")
                                .Url("https://www.tecnipesa.com/licencia"));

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
