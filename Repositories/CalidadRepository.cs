using Microsoft.EntityFrameworkCore;
using Sis.Control_de_calidad.Data;
using Sis.Control_de_calidad.Models;

namespace Sis.Control_de_calidad.Repositories
{
    public class CalidadRepository : ICalidadRepository
    {
        private readonly CalidadDbContext _context;

        public CalidadRepository(CalidadDbContext context)
        {
            _context = context;
        }

        public IEnumerable<InspeccionCalidad> ObtenerTodas()
        {
            return _context.InspeccionesCalidad
                .AsNoTracking()
                .OrderByDescending(i => i.FechaInspeccion)
                .ToList();
        }

        public InspeccionCalidad? ObtenerPorId(int id)
        {
            return _context.InspeccionesCalidad
                .AsNoTracking()
                .FirstOrDefault(i => i.Id == id);
        }

        public void Agregar(InspeccionCalidad inspeccion)
        {
            _context.InspeccionesCalidad.Add(inspeccion);
            _context.SaveChanges();
        }

        public void Actualizar(InspeccionCalidad inspeccion)
        {
            var existente = _context.InspeccionesCalidad.Find(inspeccion.Id);
            if (existente != null)
            {
                existente.Producto = inspeccion.Producto;
                existente.Inspector = inspeccion.Inspector;
                existente.FechaInspeccion = inspeccion.FechaInspeccion;
                existente.CantidadInspeccionada = inspeccion.CantidadInspeccionada;
                existente.CantidadDefectuosa = inspeccion.CantidadDefectuosa;
                existente.Estado = inspeccion.Estado;
                existente.Observaciones = inspeccion.Observaciones;
                _context.SaveChanges();
            }
        }

        public void Eliminar(int id)
        {
            var inspeccion = _context.InspeccionesCalidad.Find(id);
            if (inspeccion != null)
            {
                _context.InspeccionesCalidad.Remove(inspeccion);
                _context.SaveChanges();
            }
        }
    }
}
