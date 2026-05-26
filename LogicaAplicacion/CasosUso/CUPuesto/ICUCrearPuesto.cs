using DTOs.DTOOfertas;

namespace LogicaAplicacion.CasosUso.CUPuesto;

public interface ICUCrearPuesto
{
    DTOPuesto Crear(DTOAltaPuesto dto);
}
