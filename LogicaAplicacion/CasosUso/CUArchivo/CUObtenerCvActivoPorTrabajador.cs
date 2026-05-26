using DTOs.DTOArchivos;
using DTOs.DTOUsuarios;
using LogicaAccesoDatos.InterfacesRepositorios.InterfacesNegocio;

namespace LogicaAplicacion.CasosUso.CUArchivo;

public class CUObtenerCvActivoPorTrabajador : ICUObtenerCvActivoPorTrabajador
{
    public IRepositorioCvArchivo RepoCv { get; set; }

    public CUObtenerCvActivoPorTrabajador(IRepositorioCvArchivo repoCv)
    {
        RepoCv = repoCv;
    }

    public DTOCvArchivo? Obtener(int trabajadorId)
    {
        var cv = RepoCv.ObtenerActivoPorTrabajador(trabajadorId);
        if (cv == null) return null;

        return new DTOCvArchivo
        {
            Id = cv.Id,
            NombreArchivo = cv.NombreArchivo?.NombreArchivo,
            RutaArchivo = cv.RutaArchivo?.RutaArchivo,
            ContentType = cv.ContentType?.ContentType,
            TamanoBytes = cv.TamanoBytes?.TamanoBytes ?? 0,
            TrabajadorId = cv.TrabajadorId,
            Activo = cv.Activo
        };
    }
}
