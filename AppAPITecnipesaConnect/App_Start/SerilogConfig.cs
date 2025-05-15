using Serilog;
using System;
using System.IO;

namespace AppAPITecnipesaConnect.App_Start
{
    public static class SerilogConfig
    {
        public static void Configure()
        {
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "log-.txt");

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(logPath,
                    rollingInterval: RollingInterval.Day,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .WriteTo.Console()
                .WriteTo.Debug()
                .CreateLogger();

            Log.Information("Iniciando la aplicación...");
        }
    }
} 