using Core.Entidades;

namespace Infraestructura.Data.Repositorio;

public interface IEmpleadoRepository : IRepositorio<Empleado>
{
    void Actualizar(Empleado entidad);  
}