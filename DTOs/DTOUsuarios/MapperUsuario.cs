using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Usuarios;

namespace DTOs.DTOUsuarios;

public static class MapperUsuario
{
    // ============================================================
    // USUARIO -> DTO GENERAL
    // ============================================================

    public static DTOUsuario UsuarioToDto(Usuario usuario)
    {
        if (usuario == null)
            return null!;

        return usuario switch
        {
            Trabajador trabajador => TrabajadorToDto(trabajador),
            Empresa empresa => EmpresaToDto(empresa),
            Administrador administrador => AdministradorToDto(administrador),
            _ => UsuarioBaseToDto(usuario)
        };
    }

    private static DTOUsuario UsuarioBaseToDto(Usuario usuario)
    {
        return new DTOUsuario
        {
            Id = usuario.Id,
            Email = usuario.Email?.Email,
            FotoPerfilUrl = usuario.FotoPerfilUrl?.FotoPerfilUrl,
            EmailVerificado = usuario.EmailVerificado,
            Activo = usuario.Activo,
            EstadoCuenta = usuario.EstadoCuenta.ToString(),
            TipoUsuario = usuario.GetType().Name
        };
    }

    // ============================================================
    // TRABAJADOR -> DTO
    // ============================================================

    public static DTOTrabajador TrabajadorToDto(Trabajador trabajador)
    {
        if (trabajador == null)
            return null!;

        return new DTOTrabajador
        {
            Id = trabajador.Id,
            Email = trabajador.Email?.Email,
            FotoPerfilUrl = trabajador.FotoPerfilUrl?.FotoPerfilUrl,
            EmailVerificado = trabajador.EmailVerificado,
            Activo = trabajador.Activo,
            EstadoCuenta = trabajador.EstadoCuenta.ToString(),
            TipoUsuario = nameof(Trabajador),

            Nombre = trabajador.Nombre?.Nombre,
            Apellido = trabajador.Apellido?.Apellido,
            Cedula = trabajador.Cedula?.Cedula,
            Telefono = trabajador.Telefono?.Telefono,
            Direccion = trabajador.Direccion?.Direccion,
            Localidad = trabajador.Localidad?.Localidad,
            Edad = trabajador.Edad?.Edad ?? 0,
            DisponibilidadHoraria = trabajador.DisponibilidadHoraria?.DisponibilidadHoraria,
            ExperienciaPrevia = trabajador.ExperienciaPrevia?.ExperienciaPrevia,
            CartaPresentacion = trabajador.CartaPresentacion?.CartaPresentacion,

            CvArchivo = trabajador.CvArchivo == null ? null : new DTOCvArchivo
            {
                Id = trabajador.CvArchivo.Id,
                NombreArchivo = trabajador.CvArchivo.NombreArchivo?.NombreArchivo,
                RutaArchivo = trabajador.CvArchivo.RutaArchivo?.RutaArchivo,
                ContentType = trabajador.CvArchivo.ContentType?.ContentType,
                TamanoBytes = trabajador.CvArchivo.TamanoBytes?.TamanoBytes ?? 0,
                TrabajadorId = trabajador.CvArchivo.TrabajadorId,
                Activo = trabajador.CvArchivo.Activo
            }
        };
    }

    // ============================================================
    // EMPRESA -> DTO
    // ============================================================

    public static DTOEmpresa EmpresaToDto(Empresa empresa)
    {
        if (empresa == null)
            return null!;

        return new DTOEmpresa
        {
            Id = empresa.Id,
            Email = empresa.Email?.Email,
            FotoPerfilUrl = empresa.FotoPerfilUrl?.FotoPerfilUrl,
            EmailVerificado = empresa.EmailVerificado,
            Activo = empresa.Activo,
            EstadoCuenta = empresa.EstadoCuenta.ToString(),
            TipoUsuario = nameof(Empresa),

            NombreEmpresa = empresa.NombreEmpresa?.Nombre,
            Responsable = empresa.Responsable?.Responsable,
            Telefono = empresa.Telefono?.Telefono,
            Direccion = empresa.Direccion?.Direccion,
            Localidad = empresa.Localidad?.Localidad,
            Rut = empresa.Rut?.Rut,
            DescripcionEmpresa = empresa.DescripcionEmpresa?.Descripcion,
            PublicacionLibre = empresa.PublicacionLibre,
            OfertasAprobadasHistoricas = empresa.OfertasAprobadasHistoricas
        };
    }

    // ============================================================
    // ADMINISTRADOR -> DTO
    // ============================================================

    public static DTOAdministrador AdministradorToDto(Administrador administrador)
    {
        if (administrador == null)
            return null!;

        return new DTOAdministrador
        {
            Id = administrador.Id,
            Email = administrador.Email?.Email,
            FotoPerfilUrl = administrador.FotoPerfilUrl?.FotoPerfilUrl,
            EmailVerificado = administrador.EmailVerificado,
            Activo = administrador.Activo,
            EstadoCuenta = administrador.EstadoCuenta.ToString(),
            TipoUsuario = nameof(Administrador),

            Nombre = administrador.Nombre?.Nombre,
            Apellido = administrador.Apellido?.Apellido,
            PuedeAprobarEmpresas = administrador.PuedeAprobarEmpresas,
            PuedeAprobarOfertasLaborales = administrador.PuedeAprobarOfertasLaborales,
            PuedeBloquearCuentas = administrador.PuedeBloquearCuentas,
            PuedeModerarPublicaciones = administrador.PuedeModerarPublicaciones
        };
    }

    // ============================================================
    // REGISTRO TRABAJADOR -> ENTITY
    // ============================================================

    public static Trabajador RegistroTrabajadorToEntity(DTORegistroTrabajador dto)
    {
        if (dto == null)
            throw new ArgumentException("Los datos del trabajador son obligatorios.");

        return new Trabajador(
            new EmailUsuarioVO(dto.Email),
            new ContrasenaUsuarioVO(dto.Contrasena),
            CrearFotoPerfil(dto.FotoPerfilUrl),
            false,
            true,
            EstadoCuenta.PendienteAprobacion,

            new NombreTrabajadorVO(dto.Nombre),
            new ApellidoTrabajadorVO(dto.Apellido),
            new CedulaTrabajadorVO(dto.Cedula),
            new TelefonoTrabajadorVO(dto.Telefono),
            new DireccionTrabajadorVO(dto.Direccion),
            new LocalidadTrabajadorVO(dto.Localidad),
            new EdadTrabajadorVO(dto.Edad),
            new DisponibilidadHorariaTrabajadorVO(dto.DisponibilidadHoraria),
            CrearExperienciaPrevia(dto.ExperienciaPrevia),
            CrearCartaPresentacion(dto.CartaPresentacion)
        );
    }

    // ============================================================
    // REGISTRO EMPRESA -> ENTITY
    // ============================================================

    public static Empresa RegistroEmpresaToEntity(DTORegistroEmpresa dto)
    {
        if (dto == null)
            throw new ArgumentException("Los datos de la empresa son obligatorios.");

        return new Empresa(
            new EmailUsuarioVO(dto.Email),
            new ContrasenaUsuarioVO(dto.Contrasena),
            CrearFotoPerfil(dto.FotoPerfilUrl),
            false,
            true,
            EstadoCuenta.PendienteAprobacion,

            new NombreEmpresaVO(dto.NombreEmpresa),
            new ResponsableEmpresaVO(dto.Responsable),
            new TelefonoEmpresaVO(dto.Telefono),
            new DireccionEmpresaVO(dto.Direccion),
            new LocalidadEmpresaVO(dto.Localidad),
            CrearRut(dto.Rut),
            new DescripcionEmpresaVO(dto.DescripcionEmpresa),
            false,
            0
        );
    }

    // ============================================================
    // REGISTRO ADMINISTRADOR -> ENTITY
    // ============================================================

    public static Administrador RegistroAdministradorToEntity(DTORegistroAdministrador dto)
    {
        if (dto == null)
            throw new ArgumentException("Los datos del administrador son obligatorios.");

        return new Administrador(
            new EmailUsuarioVO(dto.Email),
            new ContrasenaUsuarioVO(dto.Contrasena),
            CrearFotoPerfil(dto.FotoPerfilUrl),
            true,
            true,
            EstadoCuenta.Aprobada,

            new NombreAdministradorVO(dto.Nombre),
            new ApellidoAdministradorVO(dto.Apellido),
            dto.PuedeAprobarEmpresas,
            dto.PuedeAprobarOfertasLaborales,
            dto.PuedeBloquearCuentas,
            dto.PuedeModerarPublicaciones
        );
    }

    // ============================================================
    // LOGIN RESPONSE
    // ============================================================

    public static DTOUsuarioLoginResponse UsuarioToLoginResponse(Usuario usuario, string? token = null)
    {
        if (usuario == null)
            return null!;

        return usuario switch
        {
            Trabajador trabajador => TrabajadorToLoginResponse(trabajador, token),
            Empresa empresa => EmpresaToLoginResponse(empresa, token),
            Administrador administrador => AdministradorToLoginResponse(administrador, token),
            _ => UsuarioBaseToLoginResponse(usuario, token)
        };
    }

    private static DTOUsuarioLoginResponse TrabajadorToLoginResponse(Trabajador trabajador, string? token)
    {
        return new DTOUsuarioLoginResponse
        {
            Id = trabajador.Id,
            Email = trabajador.Email?.Email ?? string.Empty,
            TipoUsuario = nameof(Trabajador),
            EstadoCuenta = trabajador.EstadoCuenta.ToString(),
            EmailVerificado = trabajador.EmailVerificado,
            Activo = trabajador.Activo,
            Token = token
        };
    }

    private static DTOUsuarioLoginResponse EmpresaToLoginResponse(Empresa empresa, string? token)
    {
        return new DTOUsuarioLoginResponse
        {
            Id = empresa.Id,
            Email = empresa.Email?.Email ?? string.Empty,
            TipoUsuario = nameof(Empresa),
            EstadoCuenta = empresa.EstadoCuenta.ToString(),
            EmailVerificado = empresa.EmailVerificado,
            Activo = empresa.Activo,
            Token = token
        };
    }

    private static DTOUsuarioLoginResponse AdministradorToLoginResponse(Administrador administrador, string? token)
    {
        return new DTOUsuarioLoginResponse
        {
            Id = administrador.Id,
            Email = administrador.Email?.Email ?? string.Empty,
            TipoUsuario = nameof(Administrador),
            EstadoCuenta = administrador.EstadoCuenta.ToString(),
            EmailVerificado = administrador.EmailVerificado,
            Activo = administrador.Activo,
            Token = token
        };
    }

    private static DTOUsuarioLoginResponse UsuarioBaseToLoginResponse(Usuario usuario, string? token)
    {
        return new DTOUsuarioLoginResponse
        {
            Id = usuario.Id,
            Email = usuario.Email?.Email ?? string.Empty,
            TipoUsuario = usuario.GetType().Name,
            EstadoCuenta = usuario.EstadoCuenta.ToString(),
            EmailVerificado = usuario.EmailVerificado,
            Activo = usuario.Activo,
            Token = token
        };
    }

    // ============================================================
    // HELPERS VALUE OBJECTS OPCIONALES
    // ============================================================

    private static FotoPerfilUrlUsuarioVO? CrearFotoPerfil(string? fotoPerfilUrl)
    {
        if (string.IsNullOrWhiteSpace(fotoPerfilUrl))
            return null;

        return new FotoPerfilUrlUsuarioVO(fotoPerfilUrl);
    }

    private static RutEmpresaVO? CrearRut(string? rut)
    {
        if (string.IsNullOrWhiteSpace(rut))
            return null;

        return new RutEmpresaVO(rut);
    }

    private static ExperienciaPreviaTrabajadorVO? CrearExperienciaPrevia(string? experienciaPrevia)
    {
        if (string.IsNullOrWhiteSpace(experienciaPrevia))
            return null;

        return new ExperienciaPreviaTrabajadorVO(experienciaPrevia);
    }

    private static CartaPresentacionTrabajadorVO? CrearCartaPresentacion(string? cartaPresentacion)
    {
        if (string.IsNullOrWhiteSpace(cartaPresentacion))
            return null;

        return new CartaPresentacionTrabajadorVO(cartaPresentacion);
    }
}