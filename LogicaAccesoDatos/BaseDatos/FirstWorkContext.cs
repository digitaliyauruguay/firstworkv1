using LogicaNegocio.Entidades.Archivos;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Entidades.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace LogicaAccesoDatos.BaseDatos;

public class FirstWorkContext : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; } = default!;
    public DbSet<Trabajador> Trabajadores { get; set; } = default!;
    public DbSet<Empresa> Empresas { get; set; } = default!;
    public DbSet<Administrador> Administradores { get; set; } = default!;

    public DbSet<OfertaLaboral> OfertasLaborales { get; set; } = default!;
    public DbSet<Postulacion> Postulaciones { get; set; } = default!;
    public DbSet<Rubro> Rubros { get; set; } = default!;
    public DbSet<Puesto> Puestos { get; set; } = default!;

    public DbSet<CvArchivo> CvArchivos { get; set; } = default!;

    public FirstWorkContext()
    {
    }

    public FirstWorkContext(DbContextOptions<FirstWorkContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurarUsuarios(modelBuilder);
        ConfigurarTrabajador(modelBuilder);
        ConfigurarEmpresa(modelBuilder);
        ConfigurarAdministrador(modelBuilder);

        ConfigurarRubro(modelBuilder);
        ConfigurarPuesto(modelBuilder);
        ConfigurarOfertaLaboral(modelBuilder);
        ConfigurarPostulacion(modelBuilder);
        ConfigurarCvArchivo(modelBuilder);

        ConfigurarRelaciones(modelBuilder);
    }

    private static void ConfigurarUsuarios(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().ToTable("Usuarios");

        modelBuilder.Entity<Usuario>()
            .HasDiscriminator<string>("TipoUsuario")
            .HasValue<Trabajador>("Trabajador")
            .HasValue<Empresa>("Empresa")
            .HasValue<Administrador>("Administrador");

        modelBuilder.Entity<Usuario>()
            .OwnsOne(u => u.Email, email =>
            {
                email.Property(p => p.Email)
                    .HasColumnName("EmailUsuario")
                    .HasMaxLength(150)
                    .IsRequired();
            });

        modelBuilder.Entity<Usuario>()
            .Navigation(u => u.Email)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .OwnsOne(u => u.Contrasena, contrasena =>
            {
                contrasena.Property(p => p.Contrasena)
                    .HasColumnName("ContrasenaUsuario")
                    .HasMaxLength(255)
                    .IsRequired();
            });

        modelBuilder.Entity<Usuario>()
            .Navigation(u => u.Contrasena)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .OwnsOne(u => u.FotoPerfilUrl, foto =>
            {
                foto.Property(p => p.FotoPerfilUrl)
                    .HasColumnName("FotoPerfilUrlUsuario")
                    .HasMaxLength(500)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Usuario>()
            .Navigation(u => u.FotoPerfilUrl)
            .IsRequired(false);

        modelBuilder.Entity<Usuario>()
            .Property(u => u.EmailVerificado)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.Activo)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .Property(u => u.EstadoCuenta)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        modelBuilder.Entity<Usuario>()
            .HasIndex("TipoUsuario");
    }

    private static void ConfigurarTrabajador(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.Nombre, nombre =>
            {
                nombre.Property(p => p.Nombre)
                    .HasColumnName("NombreTrabajador")
                    .HasMaxLength(100)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.Nombre)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.Apellido, apellido =>
            {
                apellido.Property(p => p.Apellido)
                    .HasColumnName("ApellidoTrabajador")
                    .HasMaxLength(100)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.Apellido)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.Cedula, cedula =>
            {
                cedula.Property(p => p.Cedula)
                    .HasColumnName("CedulaTrabajador")
                    .HasMaxLength(30)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.Cedula)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.Telefono, telefono =>
            {
                telefono.Property(p => p.Telefono)
                    .HasColumnName("TelefonoTrabajador")
                    .HasMaxLength(30)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.Telefono)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.Direccion, direccion =>
            {
                direccion.Property(p => p.Direccion)
                    .HasColumnName("DireccionTrabajador")
                    .HasMaxLength(200)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.Direccion)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.Localidad, localidad =>
            {
                localidad.Property(p => p.Localidad)
                    .HasColumnName("LocalidadTrabajador")
                    .HasMaxLength(100)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.Localidad)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.Edad, edad =>
            {
                edad.Property(p => p.Edad)
                    .HasColumnName("EdadTrabajador")
                    .IsRequired();
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.Edad)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.DisponibilidadHoraria, disponibilidad =>
            {
                disponibilidad.Property(p => p.DisponibilidadHoraria)
                    .HasColumnName("DisponibilidadHorariaTrabajador")
                    .HasMaxLength(200)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.DisponibilidadHoraria)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.ExperienciaPrevia, experiencia =>
            {
                experiencia.Property(p => p.ExperienciaPrevia)
                    .HasColumnName("ExperienciaPreviaTrabajador")
                    .HasMaxLength(1000)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.ExperienciaPrevia)
            .IsRequired(false);

        modelBuilder.Entity<Trabajador>()
            .OwnsOne(t => t.CartaPresentacion, carta =>
            {
                carta.Property(p => p.CartaPresentacion)
                    .HasColumnName("CartaPresentacionTrabajador")
                    .HasMaxLength(1000)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Trabajador>()
            .Navigation(t => t.CartaPresentacion)
            .IsRequired(false);
    }

    private static void ConfigurarEmpresa(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empresa>()
            .OwnsOne(e => e.NombreEmpresa, nombre =>
            {
                nombre.Property(p => p.Nombre)
                    .HasColumnName("NombreEmpresa")
                    .HasMaxLength(150)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Empresa>()
            .Navigation(e => e.NombreEmpresa)
            .IsRequired(false);

        modelBuilder.Entity<Empresa>()
            .OwnsOne(e => e.Responsable, responsable =>
            {
                responsable.Property(p => p.Responsable)
                    .HasColumnName("ResponsableEmpresa")
                    .HasMaxLength(150)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Empresa>()
            .Navigation(e => e.Responsable)
            .IsRequired(false);

        modelBuilder.Entity<Empresa>()
            .OwnsOne(e => e.Telefono, telefono =>
            {
                telefono.Property(p => p.Telefono)
                    .HasColumnName("TelefonoEmpresa")
                    .HasMaxLength(30)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Empresa>()
            .Navigation(e => e.Telefono)
            .IsRequired(false);

        modelBuilder.Entity<Empresa>()
            .OwnsOne(e => e.Direccion, direccion =>
            {
                direccion.Property(p => p.Direccion)
                    .HasColumnName("DireccionEmpresa")
                    .HasMaxLength(200)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Empresa>()
            .Navigation(e => e.Direccion)
            .IsRequired(false);

        modelBuilder.Entity<Empresa>()
            .OwnsOne(e => e.Localidad, localidad =>
            {
                localidad.Property(p => p.Localidad)
                    .HasColumnName("LocalidadEmpresa")
                    .HasMaxLength(100)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Empresa>()
            .Navigation(e => e.Localidad)
            .IsRequired(false);

        modelBuilder.Entity<Empresa>()
            .OwnsOne(e => e.Rut, rut =>
            {
                rut.Property(p => p.Rut)
                    .HasColumnName("RutEmpresa")
                    .HasMaxLength(30)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Empresa>()
            .Navigation(e => e.Rut)
            .IsRequired(false);

        modelBuilder.Entity<Empresa>()
            .OwnsOne(e => e.DescripcionEmpresa, descripcion =>
            {
                descripcion.Property(p => p.Descripcion)
                    .HasColumnName("DescripcionEmpresa")
                    .HasMaxLength(1000)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Empresa>()
            .Navigation(e => e.DescripcionEmpresa)
            .IsRequired(false);

        modelBuilder.Entity<Empresa>()
            .Property(e => e.PublicacionLibre)
            .HasColumnName("PublicacionLibre")
            .IsRequired();

        modelBuilder.Entity<Empresa>()
            .Property(e => e.OfertasAprobadasHistoricas)
            .HasColumnName("OfertasAprobadasHistoricas")
            .IsRequired();
    }

    private static void ConfigurarAdministrador(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>()
            .OwnsOne(a => a.Nombre, nombre =>
            {
                nombre.Property(p => p.Nombre)
                    .HasColumnName("NombreAdministrador")
                    .HasMaxLength(100)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Administrador>()
            .Navigation(a => a.Nombre)
            .IsRequired(false);

        modelBuilder.Entity<Administrador>()
            .OwnsOne(a => a.Apellido, apellido =>
            {
                apellido.Property(p => p.Apellido)
                    .HasColumnName("ApellidoAdministrador")
                    .HasMaxLength(100)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Administrador>()
            .Navigation(a => a.Apellido)
            .IsRequired(false);

        modelBuilder.Entity<Administrador>()
            .Property(a => a.PuedeAprobarEmpresas)
            .HasColumnName("PuedeAprobarEmpresas")
            .IsRequired();

        modelBuilder.Entity<Administrador>()
            .Property(a => a.PuedeAprobarOfertasLaborales)
            .HasColumnName("PuedeAprobarOfertasLaborales")
            .IsRequired();

        modelBuilder.Entity<Administrador>()
            .Property(a => a.PuedeBloquearCuentas)
            .HasColumnName("PuedeBloquearCuentas")
            .IsRequired();

        modelBuilder.Entity<Administrador>()
            .Property(a => a.PuedeModerarPublicaciones)
            .HasColumnName("PuedeModerarPublicaciones")
            .IsRequired();
    }

    private static void ConfigurarRubro(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Rubro>().ToTable("Rubros");

        modelBuilder.Entity<Rubro>()
            .OwnsOne(r => r.Nombre, nombre =>
            {
                nombre.Property(p => p.Nombre)
                    .HasColumnName("NombreRubro")
                    .HasMaxLength(100)
                    .IsRequired();
            });

        modelBuilder.Entity<Rubro>()
            .Navigation(r => r.Nombre)
            .IsRequired();

        modelBuilder.Entity<Rubro>()
            .OwnsOne(r => r.Descripcion, descripcion =>
            {
                descripcion.Property(p => p.Descripcion)
                    .HasColumnName("DescripcionRubro")
                    .HasMaxLength(500)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Rubro>()
            .Navigation(r => r.Descripcion)
            .IsRequired(false);

        modelBuilder.Entity<Rubro>()
            .Property(r => r.Activo)
            .IsRequired();
    }

    private static void ConfigurarPuesto(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Puesto>().ToTable("Puestos");

        modelBuilder.Entity<Puesto>()
            .OwnsOne(p => p.Nombre, nombre =>
            {
                nombre.Property(x => x.Nombre)
                    .HasColumnName("NombrePuesto")
                    .HasMaxLength(100)
                    .IsRequired();
            });

        modelBuilder.Entity<Puesto>()
            .Navigation(p => p.Nombre)
            .IsRequired();

        modelBuilder.Entity<Puesto>()
            .OwnsOne(p => p.Descripcion, descripcion =>
            {
                descripcion.Property(x => x.Descripcion)
                    .HasColumnName("DescripcionPuesto")
                    .HasMaxLength(500)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Puesto>()
            .Navigation(p => p.Descripcion)
            .IsRequired(false);

        modelBuilder.Entity<Puesto>()
            .Property(p => p.Activo)
            .IsRequired();
    }

    private static void ConfigurarOfertaLaboral(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OfertaLaboral>().ToTable("OfertasLaborales");

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.Titulo, titulo =>
            {
                titulo.Property(p => p.Titulo)
                    .HasColumnName("TituloOferta")
                    .HasMaxLength(150)
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.Titulo)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.Descripcion, descripcion =>
            {
                descripcion.Property(p => p.Descripcion)
                    .HasColumnName("DescripcionOferta")
                    .HasMaxLength(2000)
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.Descripcion)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.Requisitos, requisitos =>
            {
                requisitos.Property(p => p.Requisitos)
                    .HasColumnName("RequisitosOferta")
                    .HasMaxLength(1500)
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.Requisitos)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.SueldoMinimo, sueldo =>
            {
                sueldo.Property(p => p.SueldoMinimo)
                    .HasColumnName("SueldoMinimoOferta")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.SueldoMinimo)
            .IsRequired(false);

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.SueldoMaximo, sueldo =>
            {
                sueldo.Property(p => p.SueldoMaximo)
                    .HasColumnName("SueldoMaximoOferta")
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.SueldoMaximo)
            .IsRequired(false);

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.Ubicacion, ubicacion =>
            {
                ubicacion.Property(p => p.Ubicacion)
                    .HasColumnName("UbicacionOferta")
                    .HasMaxLength(200)
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.Ubicacion)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.Localidad, localidad =>
            {
                localidad.Property(p => p.Localidad)
                    .HasColumnName("LocalidadOferta")
                    .HasMaxLength(100)
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.Localidad)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.Vacantes, vacantes =>
            {
                vacantes.Property(p => p.Vacantes)
                    .HasColumnName("VacantesOferta")
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.Vacantes)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.FechaPublicacion, fecha =>
            {
                fecha.Property(p => p.FechaPublicacion)
                    .HasColumnName("FechaPublicacionOferta")
                    .HasColumnType("datetime2")
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.FechaPublicacion)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .OwnsOne(o => o.FechaFinalizacion, fecha =>
            {
                fecha.Property(p => p.FechaFinalizacion)
                    .HasColumnName("FechaFinalizacionOferta")
                    .HasColumnType("datetime2")
                    .IsRequired();
            });

        modelBuilder.Entity<OfertaLaboral>()
            .Navigation(o => o.FechaFinalizacion)
            .IsRequired(false);

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.ModalidadTrabajo)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.JornadaTrabajo)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.TurnoTrabajo)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.TipoContrato)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.EstadoOfertaLaboral)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.RequiereExperiencia)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.AptaPrimerEmpleo)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .Property(o => o.Activa)
            .IsRequired();

        modelBuilder.Entity<OfertaLaboral>()
            .HasIndex(o => o.EmpresaId);

        modelBuilder.Entity<OfertaLaboral>()
            .HasIndex(o => o.RubroId);

        modelBuilder.Entity<OfertaLaboral>()
            .HasIndex(o => o.PuestoId);

        modelBuilder.Entity<OfertaLaboral>()
            .HasIndex(o => o.EstadoOfertaLaboral);

        modelBuilder.Entity<OfertaLaboral>()
            .HasIndex(o => o.Activa);
    }

    private static void ConfigurarPostulacion(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Postulacion>().ToTable("Postulaciones");

        modelBuilder.Entity<Postulacion>()
            .OwnsOne(p => p.MensajePresentacion, mensaje =>
            {
                mensaje.Property(x => x.MensajePresentacion)
                    .HasColumnName("MensajePresentacionPostulacion")
                    .HasMaxLength(1000)
                    .IsRequired(false);
            });

        modelBuilder.Entity<Postulacion>()
            .Navigation(p => p.MensajePresentacion)
            .IsRequired(false);

        modelBuilder.Entity<Postulacion>()
            .Property(p => p.EstadoPostulacion)
            .HasConversion<string>()
            .HasMaxLength(40)
            .IsRequired();

        modelBuilder.Entity<Postulacion>()
            .Property(p => p.FueContratado)
            .IsRequired();

        modelBuilder.Entity<Postulacion>()
            .Property(p => p.Activa)
            .IsRequired();

        modelBuilder.Entity<Postulacion>()
            .HasIndex(p => new { p.TrabajadorId, p.OfertaLaboralId });
    }

    private static void ConfigurarCvArchivo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CvArchivo>().ToTable("CvArchivos");

        modelBuilder.Entity<CvArchivo>()
            .OwnsOne(c => c.NombreArchivo, nombre =>
            {
                nombre.Property(p => p.NombreArchivo)
                    .HasColumnName("NombreArchivoCv")
                    .HasMaxLength(255)
                    .IsRequired();
            });

        modelBuilder.Entity<CvArchivo>()
            .Navigation(c => c.NombreArchivo)
            .IsRequired();

        modelBuilder.Entity<CvArchivo>()
            .OwnsOne(c => c.RutaArchivo, ruta =>
            {
                ruta.Property(p => p.RutaArchivo)
                    .HasColumnName("RutaArchivoCv")
                    .HasMaxLength(500)
                    .IsRequired();
            });

        modelBuilder.Entity<CvArchivo>()
            .Navigation(c => c.RutaArchivo)
            .IsRequired();

        modelBuilder.Entity<CvArchivo>()
            .OwnsOne(c => c.ContentType, contentType =>
            {
                contentType.Property(p => p.ContentType)
                    .HasColumnName("ContentTypeCv")
                    .HasMaxLength(100)
                    .IsRequired();
            });

        modelBuilder.Entity<CvArchivo>()
            .Navigation(c => c.ContentType)
            .IsRequired();

        modelBuilder.Entity<CvArchivo>()
            .OwnsOne(c => c.TamanoBytes, tamano =>
            {
                tamano.Property(p => p.TamanoBytes)
                    .HasColumnName("TamanoBytesCv")
                    .IsRequired();
            });

        modelBuilder.Entity<CvArchivo>()
            .Navigation(c => c.TamanoBytes)
            .IsRequired();

        modelBuilder.Entity<CvArchivo>()
            .Property(c => c.Activo)
            .IsRequired();

        modelBuilder.Entity<CvArchivo>()
            .HasIndex(c => c.TrabajadorId)
            .IsUnique();
    }

    private static void ConfigurarRelaciones(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empresa>()
            .HasMany(e => e.OfertasLaborales)
            .WithOne(o => o.Empresa)
            .HasForeignKey(o => o.EmpresaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Rubro>()
            .HasMany(r => r.Puestos)
            .WithOne(p => p.Rubro)
            .HasForeignKey(p => p.RubroId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Rubro>()
            .HasMany(r => r.OfertasLaborales)
            .WithOne(o => o.Rubro)
            .HasForeignKey(o => o.RubroId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Puesto>()
            .HasMany(p => p.OfertasLaborales)
            .WithOne(o => o.Puesto)
            .HasForeignKey(o => o.PuestoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Trabajador>()
            .HasMany(t => t.Postulaciones)
            .WithOne(p => p.Trabajador)
            .HasForeignKey(p => p.TrabajadorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OfertaLaboral>()
            .HasMany(o => o.Postulaciones)
            .WithOne(p => p.OfertaLaboral)
            .HasForeignKey(p => p.OfertaLaboralId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Trabajador>()
            .HasOne(t => t.CvArchivo)
            .WithOne(c => c.Trabajador)
            .HasForeignKey<CvArchivo>(c => c.TrabajadorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}