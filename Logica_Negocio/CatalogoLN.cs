using System.Collections.Generic;
using Acceso_Datos;
using Entidades;

namespace Logica_Negocio
{
    public class CatalogoLN
    {
        private CatalogoDatos _catalogoDatos = new CatalogoDatos();

        public List<Carrera> ListarCarreras()
        {
            return _catalogoDatos.ListarCarreras();
        }

        public List<Ciclo> ListarCiclos()
        {
            return _catalogoDatos.ListarCiclos();
        }

        public List<Seccion> ListarSecciones()
        {
            return _catalogoDatos.ListarSecciones();
        }
    }
}
