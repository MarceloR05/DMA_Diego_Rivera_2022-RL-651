using System.ComponentModel.DataAnnotations;

namespace Sis.Control_de_calidad.ViewModels
{
    public class InspeccionViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "El producto debe tener entre 2 y 150 caracteres.")]
        [Display(Name = "Producto")]
        public string Producto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del inspector es obligatorio.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El inspector debe tener entre 2 y 100 caracteres.")]
        [Display(Name = "Inspector")]
        public string Inspector { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de inspección es obligatoria.")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Inspección")]
        public DateTime FechaInspeccion { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La cantidad inspeccionada es obligatoria.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad inspeccionada debe ser mayor a 0.")]
        [Display(Name = "Cantidad Inspeccionada")]
        public int CantidadInspeccionada { get; set; }

        [Required(ErrorMessage = "La cantidad defectuosa es obligatoria.")]
        [Range(0, int.MaxValue, ErrorMessage = "La cantidad defectuosa no puede ser negativa.")]
        [Display(Name = "Cantidad Defectuosa")]
        public int CantidadDefectuosa { get; set; }

        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Aprobado";

        [StringLength(500, ErrorMessage = "Las observaciones no pueden exceder los 500 caracteres.")]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        public List<string> EstadosDisponibles { get; set; } = new List<string> { "Aprobado", "Rechazado" };

        public double PorcentajeDefectos =>
            CantidadInspeccionada > 0
                ? Math.Round((double)CantidadDefectuosa / CantidadInspeccionada * 100, 2)
                : 0;

        public string ResultadoCalculado =>
            PorcentajeDefectos > 5 ? "Rechazado" : "Aprobado";
    }
}
