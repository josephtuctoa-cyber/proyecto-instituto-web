using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Persona
    {
        public int IdPersona { get; set; }
        public string Dni { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public int IdCarrera { get; set; }
        public int IdCiclo { get; set; }
        public string IdSeccion { get; set; }
    }
}
