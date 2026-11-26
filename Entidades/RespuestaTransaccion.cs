using System;

namespace Entidades
{
    /// <summary>
    /// Clase transversal para transportar el resultado de operaciones de negocio y datos (Sesiones 8-11).
    /// </summary>
    public class RespuestaTransaccion
    {
        public bool EsExitosa { get; set; }
        public string Mensaje { get; set; }

        public RespuestaTransaccion()
        {
        }

        public RespuestaTransaccion(bool esExitosa, string mensaje)
        {
            EsExitosa = esExitosa;
            Mensaje = mensaje;
        }
    }
}
