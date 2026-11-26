using System;
using System.Collections.Generic;
using Acceso_Datos;
using Entidades;

namespace Logica_Negocio
{
    /// <summary>
    /// SESIONES 08 y 09: Lógica de Negocio para Inventario de Bienes, Incidencias y Requerimientos con LINQ to SQL.
    /// </summary>
    public class SoporteInventarioLinqBLL
    {
        private readonly SoporteInventarioLinqDAL _dal = new SoporteInventarioLinqDAL();

        public List<BienInventarioVista> ListarBienes(string filtroEstado = null, string filtroTexto = null)
        {
            return _dal.ListarBienes(filtroEstado, filtroTexto);
        }

        public List<IncidenciaSoporteVista> ListarIncidencias(string filtroEstado = null)
        {
            return _dal.ListarIncidencias(filtroEstado);
        }

        public List<RequerimientoAmbienteVista> ListarRequerimientos()
        {
            return _dal.ListarRequerimientos();
        }

        public RespuestaTransaccion RegistrarBien(string cbi, string descripcion, string tipoBien, string marca, string modelo, string serie, string estado, string observacion)
        {
            if (string.IsNullOrWhiteSpace(descripcion))
            {
                return new RespuestaTransaccion(false, "La descripción del bien patrimonial es obligatoria.");
            }
            if (string.IsNullOrWhiteSpace(tipoBien))
            {
                return new RespuestaTransaccion(false, "El tipo de bien es obligatorio.");
            }
            return _dal.RegistrarBienLinq(cbi, descripcion, tipoBien, marca, modelo, serie, estado, observacion);
        }

        public RespuestaTransaccion RegistrarIncidencia(int idBien, string tipoFalla, string gravedad, string descripcion, string estado)
        {
            if (idBien <= 0)
            {
                return new RespuestaTransaccion(false, "Debe seleccionar un bien patrimonial válido.");
            }
            if (string.IsNullOrWhiteSpace(tipoFalla) || string.IsNullOrWhiteSpace(descripcion))
            {
                return new RespuestaTransaccion(false, "El tipo de falla y la descripción técnica son obligatorios.");
            }
            return _dal.RegistrarIncidenciaLinq(idBien, tipoFalla, gravedad, descripcion, estado);
        }
    }
}
