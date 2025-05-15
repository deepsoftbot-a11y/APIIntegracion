using System.Web.Http;
using AppAPITecnipesaConnect.App_Start;
using Serilog;
using System.IO;

namespace AppAPITecnipesaConnect
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            try
            {
                var logPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "Logs", "log-.txt");
                Directory.CreateDirectory(Path.GetDirectoryName(logPath));

                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Debug()
                    .WriteTo.File(logPath,
                        rollingInterval: Serilog.RollingInterval.Day,
                        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                    .WriteTo.Console()
                    .WriteTo.Debug()
                    .CreateLogger();

                Log.Information("Configurando la aplicación...");
                
                GlobalConfiguration.Configure(WebApiConfig.Register);
                AutofacConfig.Configure();
                
                Log.Information("Aplicación iniciada correctamente");
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al inicializar Serilog: {ex.Message}");
                throw;
            }
        }

        protected void Application_End()
        {
            try
            {
                Log.Information("Cerrando la aplicación...");
                Log.CloseAndFlush();
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error al cerrar Serilog: {ex.Message}");
            }
        }
    }
}
