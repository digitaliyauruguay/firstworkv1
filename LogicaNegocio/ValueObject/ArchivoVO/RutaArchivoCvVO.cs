using LogicaNegocio.Excepciones.Archivos;

namespace LogicaNegocio.ValueObjects.Archivos;

public record RutaArchivoCvVO
{
    public string RutaArchivo { get; }

    public RutaArchivoCvVO(string rutaArchivo)
    {
        if (string.IsNullOrWhiteSpace(rutaArchivo))
            throw new CvArchivoException("La ruta del archivo CV es obligatoria.");

        RutaArchivo = rutaArchivo.Trim();
    }
}
