using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entidades;

public class Empleado
{
    [Key]
    public int Id { get; set; }

    public String Nombre  { get; set; }
    
    public String Apellidos   { get; set; }
    
    public String Cargo   { get; set; }
    
    public int CompaniaId   { get; set; }
    
    [ForeignKey("CompaniaId")]
    public Compania Compania { get; set; }
}