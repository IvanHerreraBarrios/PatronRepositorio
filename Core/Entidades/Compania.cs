using System.ComponentModel.DataAnnotations;

namespace Core.Entidades;

public class Compania
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Nombre es requerido")]
    [MaxLength(100, ErrorMessage = "Nombre debe tener entre 100 caracteres")]
    public string? NombreCompania { get; set; }
    
    [Required(ErrorMessage = "Direccion es requerido")]
    [MaxLength(150, ErrorMessage = "Direccion debe tener entre 150 caracteres")]
    public string? Direccion { get; set; }
    
    [Required(ErrorMessage = "Telefono es requerido")]
    [MaxLength(40, ErrorMessage = "Telefono debe tener entre 20 caracteres")]
    public string? Telefono { get; set; }
    
    public string? Telefono2 { get; set; }
}