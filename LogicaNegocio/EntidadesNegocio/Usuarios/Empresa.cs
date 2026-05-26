using LogicaNegocio.Entidades.Ofertas;
using LogicaNegocio.Enums;
using LogicaNegocio.ValueObjects.Usuarios;

namespace LogicaNegocio.Entidades.Usuarios;

public class Empresa : Usuario
{
    public NombreEmpresaVO NombreEmpresa { get; set; } = default!;
    public ResponsableEmpresaVO Responsable { get; set; } = default!;
    public TelefonoEmpresaVO Telefono { get; set; } = default!;
    public DireccionEmpresaVO Direccion { get; set; } = default!;
    public LocalidadEmpresaVO Localidad { get; set; } = default!;
    public RutEmpresaVO? Rut { get; set; }
    public DescripcionEmpresaVO DescripcionEmpresa { get; set; } = default!;

    public bool PublicacionLibre { get; set; }
    public int OfertasAprobadasHistoricas { get; set; }

    public List<OfertaLaboral> OfertasLaborales { get; set; } = new();

    protected Empresa() { }

    public Empresa(
        EmailUsuarioVO email,
        ContrasenaUsuarioVO contrasena,
        FotoPerfilUrlUsuarioVO? fotoPerfilUrl,
        bool emailVerificado,
        bool activo,
        EstadoCuenta estadoCuenta,
        NombreEmpresaVO nombreEmpresa,
        ResponsableEmpresaVO responsable,
        TelefonoEmpresaVO telefono,
        DireccionEmpresaVO direccion,
        LocalidadEmpresaVO localidad,
        RutEmpresaVO? rut,
        DescripcionEmpresaVO descripcionEmpresa,
        bool publicacionLibre,
        int ofertasAprobadasHistoricas)
        : base(email, contrasena, fotoPerfilUrl, emailVerificado, activo, estadoCuenta)
    {
        NombreEmpresa = nombreEmpresa;
        Responsable = responsable;
        Telefono = telefono;
        Direccion = direccion;
        Localidad = localidad;
        Rut = rut;
        DescripcionEmpresa = descripcionEmpresa;
        PublicacionLibre = publicacionLibre;
        OfertasAprobadasHistoricas = ofertasAprobadasHistoricas;
    }
}
