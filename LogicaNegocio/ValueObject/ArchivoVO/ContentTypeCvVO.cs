using LogicaNegocio.Excepciones.Archivos;

namespace LogicaNegocio.ValueObjects.Archivos;

public record ContentTypeCvVO
{
    public string ContentType { get; }

    public ContentTypeCvVO(string contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            throw new CvArchivoException("El content type del archivo CV es obligatorio.");

        ContentType = contentType.Trim();
    }
}
