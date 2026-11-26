using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class AtencionTopicoVista
    {
        public int IdAtencion { get; set; }
        public string Dni { get; set; }
        public string NombreCompleto { get; set; }
        public string Carrera { get; set; }
        public string Ciclo { get; set; }
        public string Seccion { get; set; }
        public DateTime FechaHora { get; set; }
        public string Motivo { get; set; }
        public string Medicamento { get; set; }
        public bool EsAlergico { get; set; }
        public string DetalleAlergia { get; set; }
        public string SeguroSalud { get; set; }
        public string Observacion { get; set; }
    }
}
