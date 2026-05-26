namespace DTOs.DTOUsuarios;

public class DTOEmpresa : DTOUsuario
{
    public string? NombreEmpresa { get; set; }
    public string? Responsable { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public string? Localidad { get; set; }
    public string? Rut { get; set; }
    public string? DescripcionEmpresa { get; set; }
    public bool PublicacionLibre { get; set; }
    public int OfertasAprobadasHistoricas { get; set; }
}
