using Acceso_Datos;
using Entidades;

namespace Logica_Negocio
{
    public class PersonaLN
    {
        private PersonaDatos _personaDatos = new PersonaDatos();

        public Persona ObtenerPorDni(string dni)
        {
            return _personaDatos.ObtenerPorDni(dni);
        }
    }
}
