using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using Entidades;

namespace Acceso_Datos
{
    /// <summary>
    /// SESIONES 08 y 09: Acceso a Datos de Botica y Medicamentos (dbo.botica_medicamentos)
    /// combinando consultas LINQ to SQL (Where, OrderBy, InsertOnSubmit, SubmitChanges)
    /// y métodos con SqlHelper / EnterpriseDatabaseHelper.
    /// </summary>
    public class BoticaLinqDAL
    {
        public List<MedicamentoBotica> ListarMedicamentos(string filtroTexto = null, string filtroEstado = null)
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var consulta = from m in dc.botica_medicamentos
                               select m;

                if (!string.IsNullOrWhiteSpace(filtroTexto))
                {
                    string texto = filtroTexto.Trim();
                    consulta = consulta.Where(m => m.nombre.Contains(texto) || m.presentacion.Contains(texto));
                }

                if (!string.IsNullOrWhiteSpace(filtroEstado) && filtroEstado != "TODOS")
                {
                    consulta = consulta.Where(m => m.estado == filtroEstado);
                }

                return consulta
                    .OrderBy(m => m.nombre)
                    .Select(m => new MedicamentoBotica
                    {
                        IdMedicamento = m.id_medicamento,
                        Nombre = m.nombre,
                        Presentacion = m.presentacion,
                        StockActual = m.stock_actual,
                        FechaVencimiento = m.fecha_vencimiento,
                        Estado = m.estado
                    })
                    .ToList();
            }
        }

        public RespuestaTransaccion RegistrarMedicamentoLinq(MedicamentoBotica entidad)
        {
            try
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    botica_medicamentos nuevo = new botica_medicamentos
                    {
                        nombre = entidad.Nombre.Trim(),
                        presentacion = entidad.Presentacion.Trim(),
                        stock_actual = entidad.StockActual,
                        fecha_vencimiento = entidad.FechaVencimiento,
                        estado = DeterminarEstadoAutomatico(entidad.StockActual, entidad.FechaVencimiento, entidad.Estado)
                    };

                    dc.botica_medicamentos.InsertOnSubmit(nuevo);
                    dc.SubmitChanges();

                    return new RespuestaTransaccion(true, "Medicamento '" + nuevo.nombre + "' registrado exitosamente mediante LINQ to SQL.");
                }
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error en capa DAL (LINQ to SQL) al registrar medicamento: " + ex.Message);
            }
        }

        /// <summary>
        /// Ejemplo de actualización transaccional empleando EnterpriseDatabaseHelper y SqlHelper (Sesión 08).
        /// </summary>
        public RespuestaTransaccion ActualizarStockConEnterpriseLibrary(int idMedicamento, int nuevoStock, string nuevoEstado)
        {
            try
            {
                EnterpriseDatabaseHelper db = EnterpriseDatabaseHelper.CreateDatabase("conexionBD");
                string sql = @"UPDATE dbo.botica_medicamentos 
                               SET stock_actual = @stock, estado = @estado 
                               WHERE id_medicamento = @id";

                DbCommand cmd = db.GetSqlStringCommand(sql);
                db.AddInParameter(cmd, "@stock", DbType.Int32, nuevoStock);
                db.AddInParameter(cmd, "@estado", DbType.String, nuevoEstado);
                db.AddInParameter(cmd, "@id", DbType.Int32, idMedicamento);

                int filas = db.ExecuteNonQuery(cmd);
                if (filas > 0)
                {
                    return new RespuestaTransaccion(true, "Stock y estado actualizados correctamente mediante EnterpriseDatabaseHelper / SqlHelper.");
                }
                return new RespuestaTransaccion(false, "No se encontró el medicamento especificado.");
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error al actualizar stock con Enterprise Library Helper: " + ex.Message);
            }
        }

        public RespuestaTransaccion EliminarMedicamentoLinq(int idMedicamento)
        {
            try
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    bool enUso = dc.atenciones_topico.Any(a => a.medicamento_id == idMedicamento);
                    if (enUso)
                    {
                        return new RespuestaTransaccion(false, "No se puede eliminar el medicamento porque tiene atenciones de tópico asociadas.");
                    }

                    var med = dc.botica_medicamentos.FirstOrDefault(m => m.id_medicamento == idMedicamento);
                    if (med == null)
                    {
                        return new RespuestaTransaccion(false, "El medicamento no existe en la base de datos.");
                    }

                    dc.botica_medicamentos.DeleteOnSubmit(med);
                    dc.SubmitChanges();
                    return new RespuestaTransaccion(true, "Medicamento eliminado correctamente con LINQ to SQL.");
                }
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error al eliminar medicamento: " + ex.Message);
            }
        }

        private string DeterminarEstadoAutomatico(int stock, DateTime fechaVencimiento, string estadoPreferido)
        {
            if (stock <= 0) return "Agotado";
            if (fechaVencimiento <= DateTime.Today.AddDays(60)) return "Por vencer";
            if (!string.IsNullOrWhiteSpace(estadoPreferido)) return estadoPreferido;
            return "Disponible";
        }
    }
}
