namespace Infraestructura.Data.Repositorio;

public class UnidadTrabajo : IUnidadTrabajo
{
    private readonly ApplicationDbContext _db;

    // 👉 Este es el CONSTRUCTOR correcto
    public UnidadTrabajo(ApplicationDbContext db)
    {
        _db = db;
        Compania = new CompaniaRepositorio(_db);
        Empleado = new EmpleadoRepositorio(_db);
    }

    public ICompaniaRepository Compania { get; private set; }
    public IEmpleadoRepository Empleado { get; private set; }

    public async Task Guardar()
    {
        await _db.SaveChangesAsync();
    }

    // 👉 Implementación correcta de Dispose
    public void Dispose()
    {
        _db.Dispose();
    }
}