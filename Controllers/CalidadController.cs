using Microsoft.AspNetCore.Mvc;
using Sis.Control_de_calidad.Models;
using Sis.Control_de_calidad.Repositories;
using Sis.Control_de_calidad.ViewModels;

namespace Sis.Control_de_calidad.Controllers
{
    public class CalidadController : Controller
    {
        private readonly ICalidadRepository _repository;

        public CalidadController(ICalidadRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index(string? buscar, string? estado, string? inspector, string? ordenar, int pagina = 1)
        {
            var inspecciones = _repository.ObtenerTodas().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(buscar))
                inspecciones = inspecciones.Where(i =>
                    i.Producto.Contains(buscar, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(estado))
                inspecciones = inspecciones.Where(i => i.Estado == estado);

            if (!string.IsNullOrWhiteSpace(inspector))
                inspecciones = inspecciones.Where(i =>
                    i.Inspector.Contains(inspector, StringComparison.OrdinalIgnoreCase));

            inspecciones = ordenar switch
            {
                "fecha_asc" => inspecciones.OrderBy(i => i.FechaInspeccion),
                "producto" => inspecciones.OrderBy(i => i.Producto),
                "producto_desc" => inspecciones.OrderByDescending(i => i.Producto),
                _ => inspecciones.OrderByDescending(i => i.FechaInspeccion)
            };

            int registrosPorPagina = 5;
            int totalRegistros = inspecciones.Count();
            int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);
            var inspeccionesPaginadas = inspecciones
                .Skip((pagina - 1) * registrosPorPagina)
                .Take(registrosPorPagina)
                .ToList();

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            ViewBag.Inspector = inspector;
            ViewBag.Ordenar = ordenar;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.Inspectores = _repository.ObtenerTodas()
                .Select(i => i.Inspector)
                .Distinct()
                .OrderBy(i => i)
                .ToList();

            return View(inspeccionesPaginadas);
        }

        public IActionResult Dashboard()
        {
            var todas = _repository.ObtenerTodas().ToList();
            var dashboard = new DashboardCalidadViewModel
            {
                TotalInspecciones = todas.Count,
                ProductosAprobados = todas.Count(i => i.Estado == "Aprobado"),
                ProductosRechazados = todas.Count(i => i.Estado == "Rechazado"),
                PromedioRechazo = todas.Any()
                    ? Math.Round(todas.Average(i =>
                    {
                        return i.CantidadInspeccionada > 0
                            ? (double)i.CantidadDefectuosa / i.CantidadInspeccionada * 100
                            : 0;
                    }), 2)
                    : 0,
                UltimasInspecciones = todas.Take(5)
            };

            return View(dashboard);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var vm = new InspeccionViewModel
            {
                FechaInspeccion = DateTime.Today
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(InspeccionViewModel vm)
        {
            if (vm.CantidadDefectuosa > vm.CantidadInspeccionada)
                ModelState.AddModelError(nameof(vm.CantidadDefectuosa),
                    "La cantidad defectuosa no puede ser mayor que la cantidad inspeccionada.");

            if (vm.FechaInspeccion > DateTime.Today)
                ModelState.AddModelError(nameof(vm.FechaInspeccion),
                    "La fecha de inspección no puede ser futura.");

            if (!ModelState.IsValid)
            {
                vm.EstadosDisponibles = new List<string> { "Aprobado", "Rechazado" };
                return View(vm);
            }

            vm.Estado = vm.PorcentajeDefectos > 5 ? "Rechazado" : "Aprobado";

            var inspeccion = new InspeccionCalidad
            {
                Producto = vm.Producto,
                Inspector = vm.Inspector,
                FechaInspeccion = vm.FechaInspeccion,
                CantidadInspeccionada = vm.CantidadInspeccionada,
                CantidadDefectuosa = vm.CantidadDefectuosa,
                Estado = vm.Estado,
                Observaciones = vm.Observaciones
            };

            _repository.Agregar(inspeccion);
            TempData["Mensaje"] = "Inspección creada exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var inspeccion = _repository.ObtenerPorId(id);
            if (inspeccion == null) return NotFound();

            var vm = new InspeccionViewModel
            {
                Id = inspeccion.Id,
                Producto = inspeccion.Producto,
                Inspector = inspeccion.Inspector,
                FechaInspeccion = inspeccion.FechaInspeccion,
                CantidadInspeccionada = inspeccion.CantidadInspeccionada,
                CantidadDefectuosa = inspeccion.CantidadDefectuosa,
                Estado = inspeccion.Estado,
                Observaciones = inspeccion.Observaciones,
                EstadosDisponibles = new List<string> { "Aprobado", "Rechazado" }
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, InspeccionViewModel vm)
        {
            if (id != vm.Id) return NotFound();

            if (vm.CantidadDefectuosa > vm.CantidadInspeccionada)
                ModelState.AddModelError(nameof(vm.CantidadDefectuosa),
                    "La cantidad defectuosa no puede ser mayor que la cantidad inspeccionada.");

            if (vm.FechaInspeccion > DateTime.Today)
                ModelState.AddModelError(nameof(vm.FechaInspeccion),
                    "La fecha de inspección no puede ser futura.");

            if (!ModelState.IsValid)
            {
                vm.EstadosDisponibles = new List<string> { "Aprobado", "Rechazado" };
                return View(vm);
            }

            vm.Estado = vm.PorcentajeDefectos > 5 ? "Rechazado" : "Aprobado";

            var inspeccion = new InspeccionCalidad
            {
                Id = vm.Id,
                Producto = vm.Producto,
                Inspector = vm.Inspector,
                FechaInspeccion = vm.FechaInspeccion,
                CantidadInspeccionada = vm.CantidadInspeccionada,
                CantidadDefectuosa = vm.CantidadDefectuosa,
                Estado = vm.Estado,
                Observaciones = vm.Observaciones
            };

            _repository.Actualizar(inspeccion);
            TempData["Mensaje"] = "Inspección actualizada exitosamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var inspeccion = _repository.ObtenerPorId(id);
            if (inspeccion == null) return NotFound();

            var vm = new InspeccionViewModel
            {
                Id = inspeccion.Id,
                Producto = inspeccion.Producto,
                Inspector = inspeccion.Inspector,
                FechaInspeccion = inspeccion.FechaInspeccion,
                CantidadInspeccionada = inspeccion.CantidadInspeccionada,
                CantidadDefectuosa = inspeccion.CantidadDefectuosa,
                Estado = inspeccion.Estado,
                Observaciones = inspeccion.Observaciones
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var inspeccion = _repository.ObtenerPorId(id);
            if (inspeccion == null) return NotFound();
            return View(inspeccion);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Eliminar(id);
            TempData["Mensaje"] = "Inspección eliminada exitosamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
