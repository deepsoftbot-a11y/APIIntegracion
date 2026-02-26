using AppAPITecnipesaConnect.Applicacion.Lecturas;
using AppAPITecnipesaConnect.Applicacion.Ubicaciones;
using AppAPITecnipesaConnect.Applicacion.UseCase;
using AppAPITecnipesaConnect.Application.Lecturas;
using AppAPITecnipesaConnect.Domain.Lecturas.Interfaces;
using AppAPITecnipesaConnect.Applicacion.Usuarios;
using AppAPITecnipesaConnect.Application.Esperados.Commands.CreateEsperados;
using AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadoById;
using AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadosByFolio;
using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados;
using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarFolios;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Domain.Lecturas.Mapper;
using AppAPITecnipesaConnect.Domain.Lecturas.Services;
using AppAPITecnipesaConnect.Domain.Lector.Interfaces;
using AppAPITecnipesaConnect.Domain.Mapa.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Mapper;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Domain.Productos.Mapper;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Interfaces;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Mapper;
using AppAPITecnipesaConnect.Domain.Usuarios.Mapper;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using AppAPITecnipesaConnect.Infrastructure.Lecturas;
using AppAPITecnipesaConnect.Infrastructure.Repositories;
using AppAPITecnipesaConnect.Infrastructure.Services;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Net.Http;
using AppAPITecnipesaConnect.Infrastructure.Ubicaciones;
using AppAPITecnipesaConnect.Infrastructure.Usuarios;
using Autofac;
using Autofac.Core;
using Autofac.Integration.WebApi;
using FluentValidation;
using MediatR;
using Serilog;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Web.Http;

namespace AppAPITecnipesaConnect
{
    public static class AutofacConfig
    {
        public static void Configure()
        {
            var builder = new ContainerBuilder();

            // Registrar controladores Web API
            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());

            // Obtener el ensamblado actual y los ensamblados referenciados
            var assemblies = new[]
            {
                Assembly.GetExecutingAssembly(),
                typeof(IMediator).Assembly,
                typeof(ProductoAddDto).Assembly
            };

            // Registrar todos los Handlers de MediatR de los ensamblados específicos
            builder.RegisterAssemblyTypes(assemblies)
                .AsClosedTypesOf(typeof(IRequestHandler<,>))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            builder.RegisterAssemblyTypes(assemblies)
                .AsClosedTypesOf(typeof(INotificationHandler<>))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            // Registrar MediatR
            builder.RegisterType<Mediator>().As<IMediator>().InstancePerLifetimeScope();

            builder.Register<ServiceFactory>(ctx =>
            {
                var c = ctx.Resolve<IComponentContext>();
                return t => c.Resolve(t);
            });

            // Registrar Logger con contexto específico
            builder.Register(c => Log.ForContext<ILogger>())
                .As<ILogger>()
                .InstancePerLifetimeScope();

            // Configuración JWT
            builder.Register(c =>
            {
                return new JwtSettings
                {
                    SecretKey = ConfigurationManager.AppSettings["JWT:SecretKey"],
                    Issuer = ConfigurationManager.AppSettings["JWT:Issuer"],
                    Audience = ConfigurationManager.AppSettings["JWT:Audience"],
                    ExpirationMinutes = int.Parse(ConfigurationManager.AppSettings["JWT:ExpirationMinutes"])
                };
            }).AsSelf().SingleInstance();

            builder.RegisterType<JwtService>().As<IJwtService>().InstancePerLifetimeScope();

            // Registrar Repositorios
            builder.RegisterType<ProductoRepository>().As<IProductoRepository>().InstancePerLifetimeScope();
            builder.RegisterType<ZonaRepository>().As<ITRepository<RFID_ZONA>>().InstancePerLifetimeScope();
            builder.RegisterType<UsuarioRepository>().As<ITRepository<SEG_USUARIOS>>().InstancePerLifetimeScope();
            builder.RegisterType<ProcesoLecturasRepository>().As<IProcesoLecturasRepository>().InstancePerLifetimeScope();
            builder.RegisterType<LecturasCatalogoRepository>().As<ITRepository<RFID_LECTURAS_AG>>().InstancePerLifetimeScope();
            builder.RegisterType<LecturasTagRepository>().As<ITRepository<RFID_LECTURAS>>().InstancePerLifetimeScope();
            builder.RegisterType<UbicacionRepository>().As<IUbicacionRepository>().InstancePerLifetimeScope();
            builder.RegisterType<MapaRepository>().As<IMapaRepository>().InstancePerLifetimeScope();
            builder.RegisterType<LectorRepository>().As<ILectorRepository>().InstancePerLifetimeScope();

            // Contexto de base de datos
            builder.RegisterType<BD_TCEntities>().AsSelf().InstancePerLifetimeScope();

            // Registrar Mappers
            builder.RegisterType<MapProductos>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<MapZonas>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<MapUsuarios>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<MapProcesoLectura>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<MapLecturas>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<MapEsperado>().AsSelf().InstancePerLifetimeScope();

            // Registrar Casos de Uso
            builder.RegisterType<ReadingAndProcess>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<GetZona>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<GetUsuarios>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<ReadProceso>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<ReadFaltantes>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<CalcularFaltantes>().AsSelf().InstancePerLifetimeScope();

            // Notificación post-persistencia de lecturas
            builder.Register(_ => new HttpClient { Timeout = System.TimeSpan.FromSeconds(10) })
                .AsSelf().SingleInstance();
            builder.RegisterType<LecturasHttpReporter>().As<ILecturasHttpReporter>().InstancePerLifetimeScope();
            builder.RegisterType<LecturasPersistadasNotifier>().AsSelf().InstancePerLifetimeScope();
            // Registrar Validadores de manera genérica
            builder.RegisterAssemblyTypes(assemblies)
                .Where(t => t.IsClosedTypeOf(typeof(IValidator<>)))
                .AsImplementedInterfaces()
                .InstancePerLifetimeScope();

            // Registrar ProductoValidator específicamente para asegurar la inyección de dependencias
            builder.RegisterType<Domain.Productos.Validators.ProductoValidator>()
                .As<IValidator<ProductoAddDto>>()
                .InstancePerLifetimeScope();

            // Registrar ProductoUpdateValidator específicamente para asegurar la inyección de dependencias
            builder.RegisterType<Domain.Productos.Validators.ProductoUpdateValidator>()
                .As<IValidator<ProductoUpdateDto>>()
                .InstancePerLifetimeScope();

            // Registrar AgregarOrdenaminetoValidator específicamente para asegurar la inyección de dependencias
            builder.RegisterType<Domain.Productos.Validators.AgregarOrdenaminetoValidator>()
                .As<IValidator<AgregarOrdenamientoDto>>()
                .InstancePerLifetimeScope();

            // Registrar EsperadoValidator específicamente para asegurar la inyección de dependencias
            builder.RegisterType<Domain.Esperados.Validators.EsperadoValidator>()
                .As<IValidator<Domain.Esperados.DTOs.EsperadoCreateDto>>()
                .WithParameter(new ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IProcesoLecturasRepository),
                    (pi, ctx) => ctx.Resolve<IProcesoLecturasRepository>()))
                .InstancePerLifetimeScope();

            // Registrar dependencias de Esperados
            builder.RegisterType<CreateEsperadosCommand>().As<ICreateEsperadosCommand>().InstancePerLifetimeScope();
            builder.RegisterType<GetEsperadosByFolioQuery>().As<IGetEsperadosByFolioQuery>().InstancePerLifetimeScope();
            builder.RegisterType<GetEsperadoByIdQuery>().As<IGetEsperadoByIdQuery>().InstancePerLifetimeScope();
            builder.RegisterType<EsperadosRepository>().As<IEsperadosRepository>().InstancePerLifetimeScope();
            builder.RegisterType<VerificarDuplicadosEsperadosQuery>().As<IVerificarDuplicadosEsperadosQuery>().InstancePerLifetimeScope();
            builder.RegisterType<VerificarFoliosExistentesQuery>().As<IVerificarFoliosExistentesQuery>().InstancePerLifetimeScope();

            builder.RegisterType<AuthService>().As<IAuthService>().InstancePerLifetimeScope();

            // Configuración MQTT optimizada con parámetros avanzados
            builder.RegisterType<MqttPublisherService>()
                .As<IMqttPublisherService>()
                .WithParameter("host", ConfigurationManager.AppSettings["MQTT:Host"] ?? "localhost")
                .WithParameter("port", int.Parse(ConfigurationManager.AppSettings["MQTT:Port"] ?? "1883"))
                .WithParameter("user", ConfigurationManager.AppSettings["MQTT:User"] ?? "")
                .WithParameter("password", ConfigurationManager.AppSettings["MQTT:Password"] ?? "")
                .WithParameter("connectionTimeoutSeconds", int.Parse(ConfigurationManager.AppSettings["MQTT:ConnectionTimeoutSeconds"] ?? "10"))
                .WithParameter("publishTimeoutSeconds", int.Parse(ConfigurationManager.AppSettings["MQTT:PublishTimeoutSeconds"] ?? "5"))
                .WithParameter("useWebSocket", bool.Parse(ConfigurationManager.AppSettings["MQTT:UseWebSocket"] ?? "false"))
                .WithParameter("circuitBreakerFailureThreshold", int.Parse(ConfigurationManager.AppSettings["MQTT:CircuitBreakerFailureThreshold"] ?? "5"))
                .SingleInstance(); // Cambiado a Singleton para reutilizar conexión

            // Registrar el servicio MQTT para procesos de lectura
            builder.RegisterType<ProcesoLecturaMqttService>()
                .As<IProcesoLecturaMqttService>()
                .InstancePerLifetimeScope();

            // Registrar servicios de ProcesoLectura
            builder.RegisterType<Application.ProcesoLecturas.Services.ProcesoLecturaSearchService>()
                .As<Application.ProcesoLecturas.Services.Interfaces.IProcesoLecturaSearchService>()
                .InstancePerLifetimeScope();

            var container = builder.Build();
            var resolver = new AutofacWebApiDependencyResolver(container);
            GlobalConfiguration.Configuration.DependencyResolver = resolver;
        }
    }
}
