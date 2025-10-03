using Core.Entidades;

namespace Infraestructura.Data.Repositorio;

public class EmpleadoRepositorio : Repositorio<Empleado>, IEmpleadoRepository
{
    private readonly ApplicationDbContext _db;

    public EmpleadoRepositorio(ApplicationDbContext _db) : base(_db)
    {
        this._db = _db;
    }

    public void Actualizar(Empleado entidad)
    {
        var empleadoDb = _db.Empleado.FirstOrDefault(x => x.Id == entidad.Id);

        if (empleadoDb != null)
        {
            empleadoDb.Nombre = entidad.Nombre;
            empleadoDb.Apellidos = entidad.Apellidos;
            empleadoDb.Cargo = entidad.Cargo;
            empleadoDb.CompaniaId = empleadoDb.CompaniaId;
            _db.SaveChanges();
        }
    }
}