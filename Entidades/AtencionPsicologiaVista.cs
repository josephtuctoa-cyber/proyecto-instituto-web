using System;

namespace Entidades
{
    /// <summary>
    /// Entidad vista/DTO para la gestión de atenciones psicológicas (dbo.atenciones_psicologia).
    /// </summary>
    public class AtencionPsicologiaVista
    {
        public int IdAtencionPsico { get; set; }
        public int PersonaId { get; set; }
        public string DniPaciente { get; set; }
        public string NombrePaciente { get; set; }
        public int PsicologoId { get; set; }
        public string NombrePsicologo { get; set; }
        public DateTime FechaHora { get; set; }
        public string MotivoConsulta { get; set; }
        public string ObservacionNotas { get; set; }
        public string EstadoAtencion { get; set; }
    }
}
