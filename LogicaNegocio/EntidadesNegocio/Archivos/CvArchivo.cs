using LogicaNegocio.Entidades.Usuarios;
using LogicaNegocio.ValueObjects.Archivos;

namespace LogicaNegocio.Entidades.Archivos;

public class CvArchivo
{
    public int Id { get; set; }

    public NombreArchivoCvVO NombreArchivo { get; set; } = default!;
    public RutaArchivoCvVO RutaArchivo { get; set; } = default!;
    public ContentTypeCvVO ContentType { get; set; } = default!;
    public TamanoBytesCvVO TamanoBytes { get; set; } = default!;

    public int TrabajadorId { get; set; }
    public Trabajador Trabajador { get; set; } = default!;

    public bool Activo { get; set; }

    protected CvArchivo() { }

    public CvArchivo(
        NombreArchivoCvVO nombreArchivo,
        RutaArchivoCvVO rutaArchivo,
        ContentTypeCvVO contentType,
        TamanoBytesCvVO tamanoBytes,
        int trabajadorId,
        bool activo)
    {
        NombreArchivo = nombreArchivo;
        RutaArchivo = rutaArchivo;
        ContentType = contentType;
        TamanoBytes = tamanoBytes;
        TrabajadorId = trabajadorId;
        Activo = activo;
    }
}
