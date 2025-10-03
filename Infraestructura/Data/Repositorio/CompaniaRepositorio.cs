using Core.Entidades;

namespace Infraestructura.Data.Repositorio;

public class CompaniaRepositorio : Repositorio<Compania>, ICompaniaRepository   
{
    private readonly ApplicationDbContext _db;

    public CompaniaRepositorio(ApplicationDbContext _db) : base(_db)
    {
        this._db = _db;
    }

    public void Actualizar(Compania compania)
    {
        var companiaDB = _db.Compania.FirstOrDefault(x => x.Id == compania.Id);
        if (companiaDB != null)
        {
            companiaDB.NombreCompania = compania.NombreCompania;
            companiaDB.Direccion = compania.Direccion;
            companiaDB.Telefono = compania.Telefono;
            companiaDB.Telefono2 =  compania.Telefono2;
            _db.SaveChanges();
        }
    }
}