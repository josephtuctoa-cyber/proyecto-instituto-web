using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Entidades;

namespace Acceso_Datos
{
    /// <summary>
    /// Acceso a datos de Atenciones de Tópico empleando LINQ to SQL (BD_InstitutoDataContext) y SqlHelper (Sesiones 08 y 09).
    /// Soporta de forma nativa el esquema de 16 tablas de bd_instituto (dbo.atenciones_topico, dbo.personas, dbo.botica_medicamentos, dbo.usuarios)
    /// y conserva compatibilidad hacia atrás con bd_istp_argentina.
    /// </summary>
    public class AtencionTopicoDatos
    {
        private bool EsEsquemaInstituto()
        {
            object col = SqlHelper.ExecuteScalar(CommandType.Text, "SELECT COL_LENGTH('dbo.atenciones_topico', 'id_atencion_top')");
            return col != null && col != DBNull.Value;
        }

        public void RegistrarAtencionConPersona(Persona persona, AtencionTopico atencion)
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            if (EsEsquemaInstituto())
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    string dni = persona.Dni.Trim();
                    var regPersona = dc.personas.FirstOrDefault(p => p.numero_documento == dni);
                    if (regPersona != null)
                    {
                        regPersona.nombres = persona.Nombres.Trim();
                        regPersona.apellidos = persona.Apellidos.Trim();
                        dc.SubmitChanges();
                    }
                    else
                    {
                        regPersona = new personas
                        {
                            tipo_documento = "DNI",
                            numero_documento = dni,
                            nombres = persona.Nombres.Trim(),
                            apellidos = persona.Apellidos.Trim()
                        };
                        dc.personas.InsertOnSubmit(regPersona);
                        dc.SubmitChanges();
                    }

                    persona.IdPersona = regPersona.id_persona;
                    atencion.IdPersona = regPersona.id_persona;

                    // Resolver usuario que atiende (Enfermería o primer usuario activo)
                    var usrAtiende = dc.usuarios.FirstOrDefault(u => u.dni_login == "09876543" && u.estado == "Activo")
                                     ?? dc.usuarios.FirstOrDefault(u => u.estado == "Activo")
                                     ?? dc.usuarios.First();

                    // Resolver medicamento en botica_medicamentos si fue especificado
                    int? idMedicamento = null;
                    if (!string.IsNullOrWhiteSpace(atencion.Medicamento))
                    {
                        string nomMed = atencion.Medicamento.Trim();
                        var med = dc.botica_medicamentos.FirstOrDefault(m => m.nombre.Contains(nomMed) || nomMed.Contains(m.nombre));
                        if (med == null)
                        {
                            med = new botica_medicamentos
                            {
                                nombre = nomMed,
                                presentacion = "Unidad / Dosis Tópico",
                                stock_actual = 50,
                                fecha_vencimiento = DateTime.Today.AddMonths(12),
                                estado = "Disponible"
                            };
                            dc.botica_medicamentos.InsertOnSubmit(med);
                            dc.SubmitChanges();
                        }
                        else if (med.stock_actual > 0)
                        {
                            med.stock_actual -= 1;
                            if (med.stock_actual == 0) med.estado = "Agotado";
                            dc.SubmitChanges();
                        }
                        idMedicamento = med.id_medicamento;
                    }

                    // Obtener nombre de especialidad seleccionada
                    var esp = dc.especialidad.FirstOrDefault(e => e.id_especialidad == persona.IdCarrera);
                    string nombreCarrera = esp != null ? esp.nombre : "COMPUTACIÓN E INFORMÁTICA";
                    string nombreCiclo = ObtenerNombreCiclo(persona.IdCiclo);
                    string seccion = string.IsNullOrWhiteSpace(persona.IdSeccion) ? "A" : persona.IdSeccion.Trim();

                    string etiquetaAcademica = string.Format("[{0} | {1} | {2}] ", nombreCarrera, nombreCiclo, seccion);
                    string obsFinal = etiquetaAcademica + (string.IsNullOrWhiteSpace(atencion.Observacion) ? "Atención registrada en Tópico." : atencion.Observacion.Trim());

                    atenciones_topico nuevaAtencion = new atenciones_topico
                    {
                        persona_id = regPersona.id_persona,
                        atendido_por_id = usrAtiende.id_usuario,
                        fecha_hora = DateTime.Now,
                        motivo = atencion.Motivo.Trim(),
                        medicamento_id = idMedicamento,
                        es_alergico = atencion.EsAlergico,
                        detalle_alergia = (atencion.EsAlergico && !string.IsNullOrWhiteSpace(atencion.DetalleAlergia)) ? atencion.DetalleAlergia.Trim() : null,
                        seguro_salud = string.IsNullOrWhiteSpace(atencion.SeguroSalud) ? "NINGUNO" : atencion.SeguroSalud.Trim(),
                        observacion = obsFinal
                    };

                    dc.atenciones_topico.InsertOnSubmit(nuevaAtencion);
                    dc.SubmitChanges();
                    atencion.IdAtencion = nuevaAtencion.id_atencion_top;
                }
                return;
            }

            // Fallback para esquema antiguo bd_istp_argentina usando SqlHelper transaccional
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                using (SqlTransaction tr = cn.BeginTransaction())
                {
                    try
                    {
                        object idObj = SqlHelper.ExecuteScalar(
                            tr,
                            CommandType.Text,
                            "SELECT id_persona FROM dbo.personas WHERE dni = @dni",
                            SqlHelper.CreateParameter("@dni", persona.Dni.Trim()));

                        int idPersona = (idObj != null && idObj != DBNull.Value) ? Convert.ToInt32(idObj) : 0;
                        if (idPersona > 0)
                        {
                            SqlHelper.ExecuteNonQuery(
                                tr,
                                CommandType.Text,
                                @"UPDATE dbo.personas SET nombres=@nombres, apellidos=@apellidos, id_carrera=@id_carrera, id_ciclo=@id_ciclo, id_seccion=@id_seccion WHERE id_persona=@id_persona",
                                SqlHelper.CreateParameter("@id_persona", idPersona),
                                SqlHelper.CreateParameter("@nombres", persona.Nombres.Trim()),
                                SqlHelper.CreateParameter("@apellidos", persona.Apellidos.Trim()),
                                SqlHelper.CreateParameter("@id_carrera", persona.IdCarrera),
                                SqlHelper.CreateParameter("@id_ciclo", persona.IdCiclo),
                                SqlHelper.CreateParameter("@id_seccion", persona.IdSeccion.Trim()));
                        }
                        else
                        {
                            idPersona = Convert.ToInt32(SqlHelper.ExecuteScalar(
                                tr,
                                CommandType.Text,
                                @"INSERT INTO dbo.personas (dni, nombres, apellidos, id_carrera, id_ciclo, id_seccion)
                                  VALUES (@dni, @nombres, @apellidos, @id_carrera, @id_ciclo, @id_seccion);
                                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                                SqlHelper.CreateParameter("@dni", persona.Dni.Trim()),
                                SqlHelper.CreateParameter("@nombres", persona.Nombres.Trim()),
                                SqlHelper.CreateParameter("@apellidos", persona.Apellidos.Trim()),
                                SqlHelper.CreateParameter("@id_carrera", persona.IdCarrera),
                                SqlHelper.CreateParameter("@id_ciclo", persona.IdCiclo),
                                SqlHelper.CreateParameter("@id_seccion", persona.IdSeccion.Trim())));
                        }

                        atencion.IdPersona = idPersona;
                        atencion.IdAtencion = Convert.ToInt32(SqlHelper.ExecuteScalar(
                            tr,
                            CommandType.Text,
                            @"INSERT INTO dbo.atenciones_topico (id_persona, motivo, medicamento, es_alergico, detalle_alergia, seguro_salud, observacion)
                              VALUES (@id_persona, @motivo, @medicamento, @es_alergico, @detalle_alergia, @seguro_salud, @observacion);
                              SELECT CAST(SCOPE_IDENTITY() AS INT);",
                            SqlHelper.CreateParameter("@id_persona", atencion.IdPersona),
                            SqlHelper.CreateParameter("@motivo", atencion.Motivo.Trim()),
                            SqlHelper.CreateParameter("@medicamento", string.IsNullOrWhiteSpace(atencion.Medicamento) ? null : atencion.Medicamento.Trim()),
                            SqlHelper.CreateParameter("@es_alergico", atencion.EsAlergico),
                            SqlHelper.CreateParameter("@detalle_alergia", (atencion.EsAlergico && !string.IsNullOrWhiteSpace(atencion.DetalleAlergia)) ? atencion.DetalleAlergia.Trim() : null),
                            SqlHelper.CreateParameter("@seguro_salud", atencion.SeguroSalud.Trim()),
                            SqlHelper.CreateParameter("@observacion", string.IsNullOrWhiteSpace(atencion.Observacion) ? null : atencion.Observacion.Trim())));

                        tr.Commit();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<AtencionTopicoVista> ListarAtenciones(string filtroDni = null)
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            if (EsEsquemaInstituto())
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    // Consulta LINQ to SQL con JOIN entre atenciones_topico, personas y left join con botica_medicamentos (Sesión 09)
                    var query = from at in dc.atenciones_topico
                                join per in dc.personas on at.persona_id equals per.id_persona
                                join med in dc.botica_medicamentos on at.medicamento_id equals (int?)med.id_medicamento into medGroup
                                from medItem in medGroup.DefaultIfEmpty()
                                orderby at.fecha_hora descending
                                select new
                                {
                                    at.id_atencion_top,
                                    Dni = per.numero_documento,
                                    NombreCompleto = per.apellidos + ", " + per.nombres,
                                    at.fecha_hora,
                                    at.motivo,
                                    NombreMedicamento = medItem != null ? (medItem.nombre + " (" + medItem.presentacion + ")") : "Sin medicación",
                                    at.es_alergico,
                                    at.detalle_alergia,
                                    at.seguro_salud,
                                    at.observacion
                                };

                    if (!string.IsNullOrWhiteSpace(filtroDni))
                    {
                        string dniClean = filtroDni.Trim();
                        query = query.Where(x => x.Dni.StartsWith(dniClean));
                    }

                    var resultados = query.ToList();
                    List<AtencionTopicoVista> lista = new List<AtencionTopicoVista>();

                    foreach (var item in resultados)
                    {
                        string carrera = "COMPUTACIÓN E INFORMÁTICA";
                        string ciclo = "V CICLO";
                        string seccion = "A";
                        string obsLimpia = item.observacion ?? string.Empty;

                        if (obsLimpia.StartsWith("[") && obsLimpia.Contains("]"))
                        {
                            int idxFin = obsLimpia.IndexOf(']');
                            string contenido = obsLimpia.Substring(1, idxFin - 1);
                            string[] partes = contenido.Split('|');
                            if (partes.Length >= 3)
                            {
                                carrera = partes[0].Trim();
                                ciclo = partes[1].Trim();
                                seccion = partes[2].Trim();
                            }
                            obsLimpia = obsLimpia.Substring(idxFin + 1).Trim();
                        }

                        lista.Add(new AtencionTopicoVista
                        {
                            IdAtencion = item.id_atencion_top,
                            Dni = item.Dni,
                            NombreCompleto = item.NombreCompleto,
                            Carrera = carrera,
                            Ciclo = ciclo,
                            Seccion = seccion,
                            FechaHora = item.fecha_hora,
                            Motivo = item.motivo,
                            Medicamento = item.NombreMedicamento,
                            EsAlergico = item.es_alergico,
                            DetalleAlergia = item.detalle_alergia ?? string.Empty,
                            SeguroSalud = item.seguro_salud ?? "NINGUNO",
                            Observacion = obsLimpia
                        });
                    }
                    return lista;
                }
            }

            // Fallback con SqlHelper para vista vw_atenciones_topico
            List<AtencionTopicoVista> listaFallback = new List<AtencionTopicoVista>();
            string sql = @"SELECT id_atencion, dni, nombre_completo, carrera, ciclo, seccion, 
                                  fecha_hora, motivo, medicamento, es_alergico, detalle_alergia, 
                                  seguro_salud, observacion 
                           FROM dbo.vw_atenciones_topico";
            bool hayFiltro = !string.IsNullOrWhiteSpace(filtroDni);
            if (hayFiltro) sql += " WHERE dni LIKE @dni + '%'";
            sql += " ORDER BY fecha_hora DESC";

            DataTable dt = hayFiltro
                ? SqlHelper.ExecuteDataTable(CommandType.Text, sql, SqlHelper.CreateParameter("@dni", filtroDni.Trim()))
                : SqlHelper.ExecuteDataTable(CommandType.Text, sql);

            foreach (DataRow dr in dt.Rows)
            {
                listaFallback.Add(new AtencionTopicoVista
                {
                    IdAtencion = Convert.ToInt32(dr["id_atencion"]),
                    Dni = dr["dni"].ToString().Trim(),
                    NombreCompleto = dr["nombre_completo"].ToString(),
                    Carrera = dr["carrera"].ToString(),
                    Ciclo = dr["ciclo"].ToString(),
                    Seccion = dr["seccion"].ToString().Trim(),
                    FechaHora = Convert.ToDateTime(dr["fecha_hora"]),
                    Motivo = dr["motivo"].ToString(),
                    Medicamento = dr["medicamento"] == DBNull.Value ? string.Empty : dr["medicamento"].ToString(),
                    EsAlergico = Convert.ToBoolean(dr["es_alergico"]),
                    DetalleAlergia = dr["detalle_alergia"] == DBNull.Value ? string.Empty : dr["detalle_alergia"].ToString(),
                    SeguroSalud = dr["seguro_salud"].ToString(),
                    Observacion = dr["observacion"] == DBNull.Value ? string.Empty : dr["observacion"].ToString()
                });
            }
            return listaFallback;
        }

        public bool ActualizarAtencion(int idAtencion, string motivo, string medicamento)
        {
            if (EsEsquemaInstituto())
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    var reg = dc.atenciones_topico.FirstOrDefault(a => a.id_atencion_top == idAtencion);
                    if (reg == null) return false;

                    reg.motivo = motivo.Trim();
                    if (!string.IsNullOrWhiteSpace(medicamento))
                    {
                        string nomMed = medicamento.Trim();
                        var med = dc.botica_medicamentos.FirstOrDefault(m => m.nombre.Contains(nomMed) || nomMed.Contains(m.nombre));
                        if (med == null)
                        {
                            med = new botica_medicamentos
                            {
                                nombre = nomMed,
                                presentacion = "Unidad / Dosis Tópico",
                                stock_actual = 50,
                                fecha_vencimiento = DateTime.Today.AddMonths(12),
                                estado = "Disponible"
                            };
                            dc.botica_medicamentos.InsertOnSubmit(med);
                            dc.SubmitChanges();
                        }
                        reg.medicamento_id = med.id_medicamento;
                    }
                    dc.SubmitChanges();
                    return true;
                }
            }

            int filas = SqlHelper.ExecuteNonQuery(
                CommandType.Text,
                "UPDATE dbo.atenciones_topico SET motivo = @motivo, medicamento = @medicamento WHERE id_atencion = @id_atencion",
                SqlHelper.CreateParameter("@id_atencion", idAtencion),
                SqlHelper.CreateParameter("@motivo", motivo.Trim()),
                SqlHelper.CreateParameter("@medicamento", string.IsNullOrWhiteSpace(medicamento) ? null : medicamento.Trim()));
            return filas > 0;
        }

        public bool EliminarAtencion(int idAtencion)
        {
            if (EsEsquemaInstituto())
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    var reg = dc.atenciones_topico.FirstOrDefault(a => a.id_atencion_top == idAtencion);
                    if (reg == null) return false;
                    dc.atenciones_topico.DeleteOnSubmit(reg);
                    dc.SubmitChanges();
                    return true;
                }
            }

            int filas = SqlHelper.ExecuteNonQuery(
                CommandType.Text,
                "DELETE FROM dbo.atenciones_topico WHERE id_atencion = @id_atencion",
                SqlHelper.CreateParameter("@id_atencion", idAtencion));
            return filas > 0;
        }

        private string ObtenerNombreCiclo(int idCiclo)
        {
            switch (idCiclo)
            {
                case 1: return "I CICLO";
                case 2: return "II CICLO";
                case 3: return "III CICLO";
                case 4: return "IV CICLO";
                case 5: return "V CICLO";
                case 6: return "VI CICLO";
                default: return "I CICLO";
            }
        }
    }
}
