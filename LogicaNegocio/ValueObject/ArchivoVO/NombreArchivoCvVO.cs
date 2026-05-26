using LogicaNegocio.Excepciones.Archivos;

namespace LogicaNegocio.ValueObjects.Archivos;

public record NombreArchivoCvVO
{
    public string NombreArchivo { get; }

    public NombreArchivoCvVO(string nombreArchivo)
    {
        if (string.IsNullOrWhiteSpace(nombreArchivo))
            throw new CvArchivoException("El nombre del archivo CV es obligatorio.");

        NombreArchivo = nombreArchivo.Trim();
    }
}
