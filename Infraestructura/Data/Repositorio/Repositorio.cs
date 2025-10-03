using System.Linq.Expressions;
using Core.Pagination;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Data.Repositorio;

public class Repositorio<T> : IRepositorio<T> where T : class
{
    private readonly ApplicationDbContext _db;
    
    //Repositorios genericos NECESITA DBSET, ESO ENLAZA T CON LAS CLASSES

    public DbSet<T> DbSet;

    public Repositorio(ApplicationDbContext _db)
    {
        this._db = _db;
        this.DbSet = _db.Set<T>();
    }

    public async Task<IEnumerable<T>> obtenerTodos(Expression<Func<T, bool>> filtro = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null, string incluirPropiedades = null)
    {
        IQueryable<T> query = DbSet;

        if (filtro != null)
        {
            query = query.Where(filtro);
        }

        if (incluirPropiedades != null) //"compania, cargo, departamento"
        {
            foreach (var propiedad in incluirPropiedades.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(propiedad);
            }
        }

        if (orderBy != null)
        {
            return await orderBy(query).ToListAsync();
        }
        
        return await query.ToListAsync();
    }

    public async Task<PagedList<T>> obtenerTodosPaginado(Parameters parameters, Expression<Func<T, bool>> filtro = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
        string incluirPropiedades = null)
    {
        IQueryable<T> query = DbSet;

        if (filtro != null)
        {
            query = query.Where(filtro);
        }
        
        

        if (incluirPropiedades != null) //"compania, cargo, departamento"
        {
            foreach (var propiedad in incluirPropiedades.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(propiedad);
            }
        }

        if (orderBy != null)
        {
             await orderBy(query).ToListAsync();
             return PagedList<T>.ToPagedList(query, parameters.pageNumber, parameters.PageSize);
        }
        
        return PagedList<T>.ToPagedList(query, parameters.pageNumber, parameters.PageSize);
    }

    public  async Task<T> obtenerPrimero(Expression<Func<T, bool>> filtro = null, string incluirPropiedades = null)
    {
        IQueryable<T> query = DbSet;

        if (filtro != null)
        {
            query = query.Where(filtro);
        }

        if (incluirPropiedades != null) //"compania, cargo, departamento"
        {
            foreach (var propiedad in incluirPropiedades.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(propiedad);
            }
        }

        
        return await query.FirstOrDefaultAsync();
    }

    public async Task Agregar(T entidad)
    {
        await DbSet.AddAsync(entidad);
    }

    public void Eliminar(T entidad)
    {
        DbSet.Remove(entidad);  
    }
}