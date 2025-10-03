namespace Core.Pagination;

public class MetaData
{
    //Va a hace rlos calgulos
    
    public int CurrentPage  { get; set; } //Pagina actual
    public int TotalPages  { get; set; } // Total paginas
    public int PageSize  { get; set; }  // Tamano de la pagina
    public int TotalCount  { get; set; } //Total de mi base datos

    //Mi pagina actual es mayor a 1, no es la pagina 1
    public bool HasPrevios => CurrentPage > 1;
    
    //estoy en la pagina 20 Current Page no es menor que total
    public bool HasNext => CurrentPage < TotalPages;
}