using LogicaNegocio.Excepciones.Ofertas;

namespace LogicaNegocio.ValueObjects.Ofertas;

public record RequisitosOfertaLaboralVO
{
    public string Requisitos { get; }

    public RequisitosOfertaLaboralVO(string requisitos)
    {
        if (string.IsNullOrWhiteSpace(requisitos))
            throw new OfertaLaboralException("Los requisitos de la oferta laboral son obligatorios.");

        Requisitos = requisitos.Trim();
    }
}
