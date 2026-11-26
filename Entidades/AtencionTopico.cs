using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class AtencionTopico
    {
        public int IdAtencion { get; set; }
        public int IdPersona { get; set; }
        public DateTime FechaHora { get; set; }
        public string Motivo { get; set; }
        public string Medicamento { get; set; }
        public bool EsAlergico { get; set; }
        public string DetalleAlergia { get; set; }
        public string SeguroSalud { get; set; }   
        public string Observacion { get; set; }
    }
}
