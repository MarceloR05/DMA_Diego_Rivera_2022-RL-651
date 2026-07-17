using Sis.Control_de_calidad.Models;

namespace Sis.Control_de_calidad.Repositories
{
    public interface ICalidadRepository
    {
        IEnumerable<InspeccionCalidad> ObtenerTodas();
        InspeccionCalidad? ObtenerPorId(int id);
        void Agregar(InspeccionCalidad inspeccion);
        void Actualizar(InspeccionCalidad inspeccion);
        void Eliminar(int id);
    }
}
