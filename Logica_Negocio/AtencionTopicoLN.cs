using System.Collections.Generic;
using Acceso_Datos;
using Entidades;

namespace Logica_Negocio
{
    public class AtencionTopicoLN
    {
        private AtencionTopicoDatos _atencionDatos = new AtencionTopicoDatos();

        public void RegistrarAtencion(Persona persona, AtencionTopico atencion)
        {
            _atencionDatos.RegistrarAtencionConPersona(persona, atencion);
        }

        public List<AtencionTopicoVista> ListarAtenciones(string filtroDni = null)
        {
            return _atencionDatos.ListarAtenciones(filtroDni);
        }

        public void ActualizarAtencion(int idAtencion, string motivo, string medicamento)
        {
            _atencionDatos.ActualizarAtencion(idAtencion, motivo, medicamento);
        }

        public void EliminarAtencion(int idAtencion)
        {
            _atencionDatos.EliminarAtencion(idAtencion);
        }
    }
}
