namespace DTOs.DTOOfertas;

public class DTOPuesto
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public int RubroId { get; set; }
    public string? NombreRubro { get; set; }
    public bool Activo { get; set; }
}
