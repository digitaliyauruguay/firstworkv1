using LogicaNegocio.Entidades.Archivos;
using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Usuarios;

namespace LogicaNegocio.Entidades.Usuarios;

public class Trabajador : Usuario
{
    public NombreTrabajadorVO Nombre { get; set; } = default!;
    public ApellidoTrabajadorVO Apellido { get; set; } = default!;
    public CedulaTrabajadorVO Cedula { get; set; } = default!;
    public TelefonoTrabajadorVO Telefono { get; set; } = default!;
    public DireccionTrabajadorVO Direccion { get; set; } = default!;
    public LocalidadTrabajadorVO Localidad { get; set; } = default!;
    public EdadTrabajadorVO Edad { get; set; } = default!;
    public DisponibilidadHorariaTrabajadorVO DisponibilidadHoraria { get; set; } = default!;
    public ExperienciaPreviaTrabajadorVO? ExperienciaPrevia { get; set; }
    public CartaPresentacionTrabajadorVO? CartaPresentacion { get; set; }

    public CvArchivo? CvArchivo { get; set; }
    public List<Postulacion> Postulaciones { get; set; } = new();

    protected Trabajador() { }

    public Trabajador(
        EmailUsuarioVO email,
        ContrasenaUsuarioVO contrasena,
        FotoPerfilUrlUsuarioVO? fotoPerfilUrl,
        bool emailVerificado,
        bool activo,
        EstadoCuenta estadoCuenta,
        NombreTrabajadorVO nombre,
        ApellidoTrabajadorVO apellido,
        CedulaTrabajadorVO cedula,
        TelefonoTrabajadorVO telefono,
        DireccionTrabajadorVO direccion,
        LocalidadTrabajadorVO localidad,
        EdadTrabajadorVO edad,
        DisponibilidadHorariaTrabajadorVO disponibilidadHoraria,
        ExperienciaPreviaTrabajadorVO? experienciaPrevia,
        CartaPresentacionTrabajadorVO? cartaPresentacion)
        : base(email, contrasena, fotoPerfilUrl, emailVerificado, activo, estadoCuenta)
    {
        Nombre = nombre;
        Apellido = apellido;
        Cedula = cedula;
        Telefono = telefono;
        Direccion = direccion;
        Localidad = localidad;
        Edad = edad;
        DisponibilidadHoraria = disponibilidadHoraria;
        ExperienciaPrevia = experienciaPrevia;
        CartaPresentacion = cartaPresentacion;
    }
}
