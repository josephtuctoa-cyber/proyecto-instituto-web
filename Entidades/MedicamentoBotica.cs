using System;

namespace Entidades
{
    /// <summary>
    /// Entidad para la gestión de medicamentos de la botica institucional (dbo.botica_medicamentos).
    /// </summary>
    public class MedicamentoBotica
    {
        public int IdMedicamento { get; set; }
        public string Nombre { get; set; }
        public string Presentacion { get; set; }
        public int StockActual { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Estado { get; set; }
    }
}
