using Sis.Control_de_calidad.Models;

namespace Sis.Control_de_calidad.ViewModels
{
    public class DashboardCalidadViewModel
    {
        public int TotalInspecciones { get; set; }
        public int ProductosAprobados { get; set; }
        public int ProductosRechazados { get; set; }
        public double PromedioRechazo { get; set; }
        public IEnumerable<InspeccionCalidad> UltimasInspecciones { get; set; } = new List<InspeccionCalidad>();

        public int CantidadAprobados => ProductosAprobados;
        public int CantidadRechazados => ProductosRechazados;
    }
}
