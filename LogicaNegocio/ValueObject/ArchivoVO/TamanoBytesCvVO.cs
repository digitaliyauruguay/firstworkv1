using LogicaNegocio.Excepciones.Archivos;

namespace LogicaNegocio.ValueObjects.Archivos;

public record TamanoBytesCvVO
{
    public long TamanoBytes { get; }

    public TamanoBytesCvVO(long tamanoBytes)
    {
        if (tamanoBytes <= 0)
            throw new CvArchivoException("El tamaño del archivo CV debe ser mayor a cero.");

        TamanoBytes = tamanoBytes;
    }
}
