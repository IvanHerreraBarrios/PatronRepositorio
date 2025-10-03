using Core.Entidades;

namespace Infraestructura.Data.Repositorio;

public interface ICompaniaRepository : IRepositorio<Compania>
{
    void Actualizar(Compania compania);
}