using Microsoft.EntityFrameworkCore;
using Sis.Control_de_calidad.Models;

namespace Sis.Control_de_calidad.Data
{
    public class CalidadDbContext : DbContext
    {
        public CalidadDbContext(DbContextOptions<CalidadDbContext> options) : base(options)
        {
        }

        public DbSet<InspeccionCalidad> InspeccionesCalidad { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<InspeccionCalidad>().HasData(
                new InspeccionCalidad
                {
                    Id = 1,
                    Producto = "Laptop HP ProBook 450",
                    Inspector = "Carlos Méndez",
                    FechaInspeccion = new DateTime(2026, 7, 10),
                    CantidadInspeccionada = 200,
                    CantidadDefectuosa = 5,
                    Estado = "Aprobado",
                    Observaciones = "Lote dentro de los parámetros de calidad aceptables."
                },
                new InspeccionCalidad
                {
                    Id = 2,
                    Producto = "Monitor Dell 24\"",
                    Inspector = "María López",
                    FechaInspeccion = new DateTime(2026, 7, 11),
                    CantidadInspeccionada = 150,
                    CantidadDefectuosa = 12,
                    Estado = "Rechazado",
                    Observaciones = "Porcentaje de defectos supera el 5%. Se requiere reproceso."
                },
                new InspeccionCalidad
                {
                    Id = 3,
                    Producto = "Teclado Mecánico RGB",
                    Inspector = "Carlos Méndez",
                    FechaInspeccion = new DateTime(2026, 7, 12),
                    CantidadInspeccionada = 300,
                    CantidadDefectuosa = 8,
                    Estado = "Aprobado",
                    Observaciones = "Defectos menores en iluminación LED. Aceptable."
                },
                new InspeccionCalidad
                {
                    Id = 4,
                    Producto = "Mouse Inalámbrico Logitech",
                    Inspector = "Ana García",
                    FechaInspeccion = new DateTime(2026, 7, 13),
                    CantidadInspeccionada = 500,
                    CantidadDefectuosa = 30,
                    Estado = "Rechazado",
                    Observaciones = "Problemas de conectividad en lote. Retener para revisión."
                },
                new InspeccionCalidad
                {
                    Id = 5,
                    Producto = "Audífonos Sony WH-1000XM5",
                    Inspector = "María López",
                    FechaInspeccion = new DateTime(2026, 7, 14),
                    CantidadInspeccionada = 100,
                    CantidadDefectuosa = 2,
                    Estado = "Aprobado",
                    Observaciones = "Excelente calidad. Sin observaciones relevantes."
                },
                new InspeccionCalidad
                {
                    Id = 6,
                    Producto = "Cable USB-C 2m",
                    Inspector = "Ana García",
                    FechaInspeccion = new DateTime(2026, 7, 14),
                    CantidadInspeccionada = 1000,
                    CantidadDefectuosa = 15,
                    Estado = "Aprobado",
                    Observaciones = "Tasa de defectos dentro del rango permitido."
                },
                new InspeccionCalidad
                {
                    Id = 7,
                    Producto = "Disco SSD 500GB",
                    Inspector = "Carlos Méndez",
                    FechaInspeccion = new DateTime(2026, 7, 15),
                    CantidadInspeccionada = 250,
                    CantidadDefectuosa = 18,
                    Estado = "Rechazado",
                    Observaciones = "Alta tasa de fallas en sector de escritura."
                },
                new InspeccionCalidad
                {
                    Id = 8,
                    Producto = "Webcam HD 1080p",
                    Inspector = "María López",
                    FechaInspeccion = new DateTime(2026, 7, 15),
                    CantidadInspeccionada = 180,
                    CantidadDefectuosa = 4,
                    Estado = "Aprobado",
                    Observaciones = "Calidad de imagen consistente en todo el lote."
                },
                new InspeccionCalidad
                {
                    Id = 9,
                    Producto = "Router TP-Link AX3000",
                    Inspector = "Ana García",
                    FechaInspeccion = new DateTime(2026, 7, 16),
                    CantidadInspeccionada = 120,
                    CantidadDefectuosa = 3,
                    Estado = "Aprobado",
                    Observaciones = "Rendimiento de señal dentro de especificaciones."
                },
                new InspeccionCalidad
                {
                    Id = 10,
                    Producto = "Impresora Canon PIXMA",
                    Inspector = "Carlos Méndez",
                    FechaInspeccion = new DateTime(2026, 7, 16),
                    CantidadInspeccionada = 80,
                    CantidadDefectuosa = 6,
                    Estado = "Rechazado",
                    Observaciones = "Problemas de alimentación de papel en多个 unidades."
                }
            );
        }
    }
}
