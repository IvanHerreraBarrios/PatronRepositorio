using System.Linq.Expressions;
using Core.Pagination;

namespace Infraestructura.Data.Repositorio;

public interface IRepositorio<T> where T : class
{
    Task<IEnumerable<T>> obtenerTodos(
    //Fiiltro -> expresion lambda como Where(e => e.id == id)
    Expression<Func<T, bool>> filtro = null,
    //Ordenamiento
    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
    // "Compania, Cargo", es para traer otras entidades en la relacion
    string incluirPropiedades = null
    
        );
    
    Task<PagedList<T>> obtenerTodosPaginado(
        Parameters parameters,
        //Fiiltro -> expresion lambda como Where(e => e.id == id)
        Expression<Func<T, bool>> filtro = null,
        //Ordenamiento
        Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
        // "Compania, Cargo", es para traer otras entidades en la relacion
        string incluirPropiedades = null
    
    );

    Task<T> obtenerPrimero(
        //Fiiltro -> expresion lambda como Where(e => e.id == id)
        Expression<Func<T, bool>> filtro = null,
        // "Compania, Cargo", es para traer otras entidades en la relacion
        string incluirPropiedades = null
        );
    
    Task Agregar(T entidad);    
    
    //REMOVE Y UPDATE NO SE AGREGAN TASK, PUES ESOS 2 PARA ENTITY FRAMEWORK SON SINCRONOS
    void Eliminar(T entidad);
    
    //En update no se pone aqui, pues cada clase tiene diferentes propiedades
}