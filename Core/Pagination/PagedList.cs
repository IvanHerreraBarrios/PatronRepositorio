namespace Core.Pagination;

public class PagedList<T> : List<T> 
{
    public MetaData MetaData { get; set; }

    public PagedList(List<T> list, int count, int pageNumber, int pageSize)
    {
        MetaData = new MetaData
        {
            CurrentPage = pageNumber,
            TotalPages = (int)Math.Ceiling(count / (double)pageSize), //1.5 se transforma a 2
            PageSize = pageSize,
            TotalCount = count
        };
        AddRange(list);

    }

    public static PagedList<T> ToPagedList(IEnumerable<T> source, int pageNumber, int pageSize)
    {
        var count = source.Count();
        // suponiendo estoy en pagina 1 - 10, no saltes ninguna pagina
        // pero estoy en pagina 2-1 = 1, 1 * 10 = salta los primeros 10
        var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        
        return new PagedList<T>(items, count, pageNumber, pageSize);
    }
    
}