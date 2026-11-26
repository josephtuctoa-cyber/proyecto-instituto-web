using System;
using System.Collections.Generic;
using Acceso_Datos;
using Entidades;

namespace Logica_Negocio
{
    /// <summary>
    /// SESIONES 08 y 09: Lógica de Negocio para Botica y Medicamentos (LINQ to SQL + EnterpriseDatabaseHelper / SqlHelper).
    /// </summary>
    public class BoticaLinqBLL
    {
        private readonly BoticaLinqDAL _boticaDal = new BoticaLinqDAL();

        public List<MedicamentoBotica> ListarMedicamentos(string filtroTexto = null, string filtroEstado = null)
        {
            return _boticaDal.ListarMedicamentos(filtroTexto, filtroEstado);
        }

        public RespuestaTransaccion RegistrarMedicamento(MedicamentoBotica entidad)
        {
            if (entidad == null)
            {
                return new RespuestaTransaccion(false, "Los datos del medicamento no pueden ser nulos.");
            }
            if (string.IsNullOrWhiteSpace(entidad.Nombre))
            {
                return new RespuestaTransaccion(false, "El nombre del medicamento es obligatorio.");
            }
            if (string.IsNullOrWhiteSpace(entidad.Presentacion))
            {
                return new RespuestaTransaccion(false, "La presentación del medicamento es obligatoria.");
            }
            if (entidad.StockActual < 0)
            {
                return new RespuestaTransaccion(false, "El stock actual no puede ser un número negativo.");
            }

            return _boticaDal.RegistrarMedicamentoLinq(entidad);
        }

        public RespuestaTransaccion ActualizarStockConEnterpriseLibrary(int idMedicamento, int nuevoStock, string nuevoEstado)
        {
            if (idMedicamento <= 0)
            {
                return new RespuestaTransaccion(false, "Identificador de medicamento inválido.");
            }
            if (nuevoStock < 0)
            {
                return new RespuestaTransaccion(false, "El stock no puede ser menor a cero.");
            }
            if (nuevoStock == 0)
            {
                nuevoEstado = "Agotado";
            }
            return _boticaDal.ActualizarStockConEnterpriseLibrary(idMedicamento, nuevoStock, nuevoEstado);
        }

        public RespuestaTransaccion EliminarMedicamento(int idMedicamento)
        {
            if (idMedicamento <= 0)
            {
                return new RespuestaTransaccion(false, "Seleccione un medicamento válido para eliminar.");
            }
            return _boticaDal.EliminarMedicamentoLinq(idMedicamento);
        }
    }
}
