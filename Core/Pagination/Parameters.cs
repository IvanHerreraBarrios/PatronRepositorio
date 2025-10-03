namespace Core.Pagination;

public class Parameters
{
    //Maximo de tamano que el usuario me puede pedir
    private const int maxPagSize = 50;
    
    //Q pagina voy
    public int pageNumber { get; set; } = 1;

    //Page size es un calculo, privada el nombre y publica la configuracion
    private int _pageSize = 10;

    public int PageSize
    {
        get => _pageSize;
        //El valor que manda el usuario es mayor a 50, es invalido, usa mi 50, si no es valido
        set => _pageSize = (value > maxPagSize) ? maxPagSize : value;
    }

}