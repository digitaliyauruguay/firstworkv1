using LogicaAccesoDatos.BaseDatos;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;
using LogicaAccesoDatos.Repositorios;

using LogicaAplicacion.CasosUso.CUUsuario;
using LogicaAplicacion.CasosUso.CUOfertaLaboral;
using LogicaAplicacion.CasosUso.CUPostulacion;
using LogicaAplicacion.CasosUso.CURubro;
using LogicaAplicacion.CasosUso.CUPuesto;
using LogicaAplicacion.CasosUso.CUArchivo;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using System.Text;

namespace WebApiFirstWork
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            const string CorsPolicyName = "AllowFrontendDev";

            // ============================================================
            // CONTROLLERS
            // ============================================================

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // ============================================================
            // CORS LOCAL
            // ============================================================

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(CorsPolicyName, policy =>
                {
                    policy
                        .WithOrigins(
                            "http://localhost:5173",
                            "https://localhost:5173",
                            "http://localhost:3000",
                            "https://localhost:3000",
                            "http://localhost:3001",
                            "https://localhost:3001"
                        )
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            // ============================================================
            // SWAGGER + JWT
            // ============================================================

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "WebApiFirstWork",
                    Version = "v1"
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Pegá el token así: Bearer TU_TOKEN",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            // ============================================================
            // DB CONTEXT
            // ============================================================

            builder.Services.AddDbContext<FirstWorkContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    )
                )
            );

            // ============================================================
            // REPOSITORIOS - USUARIOS
            // ============================================================

            builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuarioEF>();
            builder.Services.AddScoped<IRepositorioTrabajador, RepositorioTrabajadorEF>();
            builder.Services.AddScoped<IRepositorioEmpresa, RepositorioEmpresaEF>();
            builder.Services.AddScoped<IRepositorioAdministrador, RepositorioAdministradorEF>();

            // ============================================================
            // REPOSITORIOS - NEGOCIO
            // ============================================================

            builder.Services.AddScoped<IRepositorioOfertaLaboral, RepositorioOfertaLaboralEF>();
            builder.Services.AddScoped<IRepositorioPostulacion, RepositorioPostulacionEF>();
            builder.Services.AddScoped<IRepositorioRubro, RepositorioRubroEF>();
            builder.Services.AddScoped<IRepositorioPuesto, RepositorioPuestoEF>();
            builder.Services.AddScoped<IRepositorioCvArchivo, RepositorioCvArchivoEF>();

            // ============================================================
            // CASOS DE USO - USUARIOS
            // ============================================================

            builder.Services.AddScoped<ICULoginUsuario, CULoginUsuario>();
            builder.Services.AddScoped<ICURegistroTrabajador, CURegistroTrabajador>();
            builder.Services.AddScoped<ICURegistroEmpresa, CURegistroEmpresa>();
            builder.Services.AddScoped<ICURegistroAdministrador, CURegistroAdministrador>();
            builder.Services.AddScoped<ICUObtenerUsuarioPorId, CUObtenerUsuarioPorId>();
            builder.Services.AddScoped<ICUObtenerTodosUsuarios, CUObtenerTodosUsuarios>();
            builder.Services.AddScoped<ICUDeshabilitarUsuario, CUDeshabilitarUsuario>();
            builder.Services.AddScoped<ICUObtenerEmpresasPendientes, CUObtenerEmpresasPendientes>();

            // ============================================================
            // CASOS DE USO - EMPRESAS / ADMIN
            // ============================================================

            builder.Services.AddScoped<ICUAprobarEmpresa, CUAprobarEmpresa>();
            builder.Services.AddScoped<ICURechazarEmpresa, CURechazarEmpresa>();

            // ============================================================
            // CASOS DE USO - OFERTAS LABORALES
            // ============================================================

            builder.Services.AddScoped<ICUCrearOfertaLaboral, CUCrearOfertaLaboral>();
            builder.Services.AddScoped<ICUEliminarOfertaLaboral, CUEliminarOfertaLaboral>();
            builder.Services.AddScoped<ICUObtenerOfertaPorId, CUObtenerOfertaPorId>();
            builder.Services.AddScoped<ICUAprobarOfertaLaboral, CUAprobarOfertaLaboral>();
            builder.Services.AddScoped<ICURechazarOfertaLaboral, CURechazarOfertaLaboral>();

            // ============================================================
            // CASOS DE USO - POSTULACIONES
            // ============================================================

            builder.Services.AddScoped<ICUPostularTrabajador, CUPostularTrabajador>();
            builder.Services.AddScoped<ICUObtenerPostulacionesPorOferta, CUObtenerPostulacionesPorOferta>();
            builder.Services.AddScoped<ICUObtenerPostulacionesPorTrabajador, CUObtenerPostulacionesPorTrabajador>();
            builder.Services.AddScoped<ICUCambiarEstadoPostulacion, CUCambiarEstadoPostulacion>();
            builder.Services.AddScoped<ICUCancelarPostulacion, CUCancelarPostulacion>();

            // ============================================================
            // CASOS DE USO - RUBROS
            // ============================================================

            builder.Services.AddScoped<ICUCrearRubro, CUCrearRubro>();
            builder.Services.AddScoped<ICUEliminarRubro, CUEliminarRubro>();
            builder.Services.AddScoped<ICUObtenerRubroPorId, CUObtenerRubroPorId>();

            // ============================================================
            // CASOS DE USO - PUESTOS
            // ============================================================

            builder.Services.AddScoped<ICUCrearPuesto, CUCrearPuesto>();
            builder.Services.AddScoped<ICUEliminarPuesto, CUEliminarPuesto>();
            builder.Services.AddScoped<ICUObtenerPuestoPorId, CUObtenerPuestoPorId>();

            // ============================================================
            // CASOS DE USO - CV ARCHIVO
            // ============================================================

            builder.Services.AddScoped<ICUObtenerCvActivoPorTrabajador, CUObtenerCvActivoPorTrabajador>();
            builder.Services.AddScoped<ICUEliminarCvArchivo, CUEliminarCvArchivo>();

            // ============================================================
            // JWT
            // ============================================================

            var claveSecreta = builder.Configuration["Jwt:ClaveSecreta"]
                ?? "ZWRpw6fDo28gZW0gY29tcHV0YWRvcmE=";

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.ASCII.GetBytes(claveSecreta)
                    ),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

            builder.Services.AddAuthorization();

            // ============================================================
            // SESSION
            // ============================================================

            builder.Services.AddDistributedMemoryCache();

            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // ============================================================
            // DEBUG LOCAL
            // ============================================================

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            // ============================================================
            // TEST DB LOCAL
            // ============================================================

            using (var scope = app.Services.CreateScope())
            {
                var ctx = scope.ServiceProvider.GetRequiredService<FirstWorkContext>();

                try
                {
                    ctx.Database.OpenConnection();
                    Console.WriteLine("DB FIRSTWORK CONECTADA OK");
                    ctx.Database.CloseConnection();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR DB FIRSTWORK:");
                    Console.WriteLine(ex.ToString());
                }
            }

            // ============================================================
            // PIPELINE
            // ============================================================

            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApiFirstWork v1");
                c.RoutePrefix = "swagger";
            });

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.UseCors(CorsPolicyName);

            app.UseSession();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}