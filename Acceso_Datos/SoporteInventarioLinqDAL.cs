using System;
using System.Collections.Generic;
using System.Linq;
using Entidades;

namespace Acceso_Datos
{
    /// <summary>
    /// SESIONES 08 y 09: Acceso a Datos con LINQ to SQL para las tablas de Soporte e Inventario:
    /// dbo.especialidad, dbo.almacen, dbo.ambiente, dbo.bien, dbo.incidencias y dbo.requerimientos.
    /// </summary>
    public class SoporteInventarioLinqDAL
    {
        public List<BienInventarioVista> ListarBienes(string filtroEstado = null, string filtroTexto = null)
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var query = from b in dc.bien
                            join alm in dc.almacen on b.id_almacen equals alm.id_almacen
                            join esp in dc.especialidad on alm.id_especialidad equals esp.id_especialidad
                            orderby b.fecha_ingreso descending, b.id_bien descending
                            select new BienInventarioVista
                            {
                                IdBien = b.id_bien,
                                IdAlmacen = b.id_almacen,
                                NombreAlmacen = alm.nombre,
                                Especialidad = esp.nombre,
                                Cbi = b.cbi,
                                Descripcion = b.descripcion,
                                TipoBien = b.tipo_bien,
                                Marca = b.marca,
                                Modelo = b.modelo,
                                Serie = b.serie,
                                Procedencia = b.procedencia,
                                FechaIngreso = b.fecha_ingreso,
                                Estado = b.estado,
                                Observacion = b.observacion
                            };

                if (!string.IsNullOrWhiteSpace(filtroEstado) && filtroEstado != "TODOS")
                {
                    query = query.Where(x => x.Estado == filtroEstado);
                }

                if (!string.IsNullOrWhiteSpace(filtroTexto))
                {
                    string txt = filtroTexto.Trim();
                    query = query.Where(x => x.Descripcion.Contains(txt) || x.Cbi.Contains(txt) || x.Marca.Contains(txt));
                }

                return query.ToList();
            }
        }

        public List<IncidenciaSoporteVista> ListarIncidencias(string filtroEstado = null)
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var query = from inc in dc.incidencias
                            join b in dc.bien on inc.id_bien equals b.id_bien
                            join uRep in dc.usuarios on inc.reportador_id equals uRep.id_usuario
                            join pRep in dc.personas on uRep.id_persona equals pRep.id_persona
                            orderby inc.fecha_reporte descending
                            select new IncidenciaSoporteVista
                            {
                                IdIncidencia = inc.id_incidencia,
                                IdBien = b.id_bien,
                                CbiBien = b.cbi,
                                DescripcionBien = b.descripcion + " (" + b.marca + " " + b.modelo + ")",
                                ReportadorId = uRep.id_usuario,
                                NombreReportador = pRep.nombres + " " + pRep.apellidos,
                                TecnicoId = inc.tecnico_id,
                                NombreTecnico = "Soporte Técnico IESTPA",
                                FechaReporte = inc.fecha_reporte,
                                FechaCierre = inc.fecha_cierre,
                                TipoFalla = inc.tipo_falla,
                                Gravedad = inc.gravedad,
                                Descripcion = inc.descripcion,
                                SolucionAplicada = inc.solucion_aplicada,
                                Estado = inc.estado
                            };

                if (!string.IsNullOrWhiteSpace(filtroEstado) && filtroEstado != "TODOS")
                {
                    query = query.Where(x => x.Estado == filtroEstado);
                }

                return query.ToList();
            }
        }

        public List<RequerimientoAmbienteVista> ListarRequerimientos()
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var query = from req in dc.requerimientos
                            join uSol in dc.usuarios on req.solicitante_id equals uSol.id_usuario
                            join pSol in dc.personas on uSol.id_persona equals pSol.id_persona
                            join amb in dc.ambiente on req.id_ambiente equals (int?)amb.id_ambiente into ambGroup
                            from ambItem in ambGroup.DefaultIfEmpty()
                            orderby req.fecha_solicitud descending
                            select new RequerimientoAmbienteVista
                            {
                                IdRequerimiento = req.id_requerimiento,
                                SolicitanteId = req.solicitante_id,
                                NombreSolicitante = pSol.nombres + " " + pSol.apellidos,
                                IdAmbiente = req.id_ambiente,
                                NombreAmbiente = ambItem != null ? ambItem.nombre : "General",
                                TipoServicio = req.tipo_servicio,
                                Prioridad = req.prioridad,
                                Descripcion = req.descripcion,
                                FechaSolicitud = req.fecha_solicitud,
                                Estado = req.estado,
                                ObservacionResolucion = req.observacion_resolucion
                            };

                return query.ToList();
            }
        }

        public RespuestaTransaccion RegistrarBienLinq(string cbi, string descripcion, string tipoBien, string marca, string modelo, string serie, string estado, string observacion)
        {
            try
            {
                DatabaseInitializer.AsegurarDatosIniciales();
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    var alm = dc.almacen.FirstOrDefault(a => a.estado == "Activo") ?? dc.almacen.First();

                    if (!string.IsNullOrWhiteSpace(cbi) && dc.bien.Any(b => b.cbi == cbi.Trim()))
                    {
                        return new RespuestaTransaccion(false, "El código patrimonial CBI '" + cbi + "' ya se encuentra registrado.");
                    }

                    bien nuevoBien = new bien
                    {
                        id_almacen = alm.id_almacen,
                        cbi = string.IsNullOrWhiteSpace(cbi) ? ("CBI-" + DateTime.Now.ToString("yyyyMMddHHmm")) : cbi.Trim(),
                        descripcion = descripcion.Trim(),
                        tipo_bien = tipoBien.Trim(),
                        marca = string.IsNullOrWhiteSpace(marca) ? "Genérico" : marca.Trim(),
                        modelo = string.IsNullOrWhiteSpace(modelo) ? "Estándar" : modelo.Trim(),
                        serie = string.IsNullOrWhiteSpace(serie) ? ("SN-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()) : serie.Trim(),
                        procedencia = "IESTP Argentina",
                        fecha_ingreso = DateTime.Today,
                        estado = estado,
                        observacion = string.IsNullOrWhiteSpace(observacion) ? null : observacion.Trim()
                    };

                    dc.bien.InsertOnSubmit(nuevoBien);
                    dc.SubmitChanges();

                    return new RespuestaTransaccion(true, "Bien patrimonial registrado exitosamente mediante LINQ to SQL.");
                }
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error al registrar bien: " + ex.Message);
            }
        }

        public RespuestaTransaccion RegistrarIncidenciaLinq(int idBien, string tipoFalla, string gravedad, string descripcion, string estado)
        {
            try
            {
                DatabaseInitializer.AsegurarDatosIniciales();
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    var usrRep = dc.usuarios.FirstOrDefault(u => u.estado == "Activo") ?? dc.usuarios.First();
                    incidencias nueva = new incidencias
                    {
                        id_bien = idBien,
                        reportador_id = usrRep.id_usuario,
                        tecnico_id = usrRep.id_usuario,
                        fecha_reporte = DateTime.Now,
                        tipo_falla = tipoFalla.Trim(),
                        gravedad = gravedad,
                        descripcion = descripcion.Trim(),
                        solucion_aplicada = "Pendiente de evaluación técnica",
                        estado = string.IsNullOrWhiteSpace(estado) ? "Abierta" : estado
                    };

                    dc.incidencias.InsertOnSubmit(nueva);
                    dc.SubmitChanges();
                    return new RespuestaTransaccion(true, "Incidencia técnica registrada correctamente con LINQ to SQL.");
                }
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error al registrar incidencia: " + ex.Message);
            }
        }
    }
}
