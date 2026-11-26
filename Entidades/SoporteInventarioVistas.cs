using System;

namespace Entidades
{
    /// <summary>
    /// Entidades de vista para el módulo de Soporte Técnico, Inventario de Bienes y Requerimientos
    /// (tablas dbo.especialidad, dbo.almacen, dbo.ambiente, dbo.bien, dbo.incidencias, dbo.requerimientos).
    /// </summary>
    public class BienInventarioVista
    {
        public int IdBien { get; set; }
        public int IdAlmacen { get; set; }
        public string NombreAlmacen { get; set; }
        public string Especialidad { get; set; }
        public string Cbi { get; set; }
        public string Descripcion { get; set; }
        public string TipoBien { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Serie { get; set; }
        public string Procedencia { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Estado { get; set; }
        public string Observacion { get; set; }
    }

    public class IncidenciaSoporteVista
    {
        public int IdIncidencia { get; set; }
        public int IdBien { get; set; }
        public string CbiBien { get; set; }
        public string DescripcionBien { get; set; }
        public int ReportadorId { get; set; }
        public string NombreReportador { get; set; }
        public int? TecnicoId { get; set; }
        public string NombreTecnico { get; set; }
        public DateTime FechaReporte { get; set; }
        public DateTime? FechaCierre { get; set; }
        public string TipoFalla { get; set; }
        public string Gravedad { get; set; }
        public string Descripcion { get; set; }
        public string SolucionAplicada { get; set; }
        public string Estado { get; set; }
    }

    public class RequerimientoAmbienteVista
    {
        public int IdRequerimiento { get; set; }
        public int SolicitanteId { get; set; }
        public string NombreSolicitante { get; set; }
        public int? IdAmbiente { get; set; }
        public string NombreAmbiente { get; set; }
        public string TipoServicio { get; set; }
        public string Prioridad { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; }
        public string ObservacionResolucion { get; set; }
    }
}
