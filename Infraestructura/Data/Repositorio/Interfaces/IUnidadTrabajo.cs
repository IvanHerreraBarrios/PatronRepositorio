namespace Infraestructura.Data.Repositorio;

public interface IUnidadTrabajo : IDisposable
{
    ICompaniaRepository Compania { get; }
    
    IEmpleadoRepository Empleado { get; }
    
    //este es el save changes
    Task Guardar();
}