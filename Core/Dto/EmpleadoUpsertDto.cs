namespace Core.Dto;

public class EmpleadoUpsertDto
{
   
    public int Id { get; set; }

    public String Nombre  { get; set; }
    
    public String Apellidos   { get; set; }
    
    public String Cargo   { get; set; }
    
    public int CompaniaId   { get; set; }
    
}