using System;
using System.Collections.Generic;
using System.Linq;
using Entidades;

namespace Acceso_Datos
{
    /// <summary>
    /// SESIONES 08 y 09: Acceso a Datos para Bienestar y Psicología (dbo.atenciones_psicologia)
    /// empleando LINQ to SQL con consultas relacionales JOIN entre atenciones_psicologia, personas y usuarios.
    /// </summary>
    public class PsicologiaLinqDAL
    {
        public List<AtencionPsicologiaVista> ListarAtencionesPsicologia(string filtroDni = null, string filtroEstado = null)
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var query = from ap in dc.atenciones_psicologia
                            join pac in dc.personas on ap.persona_id equals pac.id_persona
                            join usrPsi in dc.usuarios on ap.psicologo_id equals usrPsi.id_usuario
                            join perPsi in dc.personas on usrPsi.id_persona equals perPsi.id_persona
                            orderby ap.fecha_hora descending
                            select new AtencionPsicologiaVista
                            {
                                IdAtencionPsico = ap.id_atencion_psico,
                                PersonaId = pac.id_persona,
                                DniPaciente = pac.numero_documento,
                                NombrePaciente = pac.apellidos + ", " + pac.nombres,
                                PsicologoId = usrPsi.id_usuario,
                                NombrePsicologo = perPsi.nombres + " " + perPsi.apellidos,
                                FechaHora = ap.fecha_hora,
                                MotivoConsulta = ap.motivo_consulta,
                                ObservacionNotas = ap.observacion_notas,
                                EstadoAtencion = ap.estado_atencion
                            };

                if (!string.IsNullOrWhiteSpace(filtroDni))
                {
                    string dni = filtroDni.Trim();
                    query = query.Where(x => x.DniPaciente.StartsWith(dni) || x.NombrePaciente.Contains(dni));
                }

                if (!string.IsNullOrWhiteSpace(filtroEstado) && filtroEstado != "TODOS")
                {
                    query = query.Where(x => x.EstadoAtencion == filtroEstado);
                }

                return query.ToList();
            }
        }

        public RespuestaTransaccion RegistrarAtencionPsicologia(string dniPaciente, string nombresPaciente, string apellidosPaciente, string motivoConsulta, string observacionNotas, string estadoAtencion)
        {
            try
            {
                DatabaseInitializer.AsegurarDatosIniciales();

                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    string dni = dniPaciente.Trim();
                    var persona = dc.personas.FirstOrDefault(p => p.numero_documento == dni);
                    if (persona == null)
                    {
                        persona = new personas
                        {
                            tipo_documento = "DNI",
                            numero_documento = dni,
                            nombres = nombresPaciente.Trim(),
                            apellidos = apellidosPaciente.Trim()
                        };
                        dc.personas.InsertOnSubmit(persona);
                        dc.SubmitChanges();
                    }
                    else
                    {
                        persona.nombres = nombresPaciente.Trim();
                        persona.apellidos = apellidosPaciente.Trim();
                        dc.SubmitChanges();
                    }

                    var usrPsicologo = dc.usuarios.FirstOrDefault(u => u.dni_login == "45612378" && u.estado == "Activo")
                                       ?? dc.usuarios.FirstOrDefault(u => u.estado == "Activo")
                                       ?? dc.usuarios.First();

                    atenciones_psicologia nueva = new atenciones_psicologia
                    {
                        persona_id = persona.id_persona,
                        psicologo_id = usrPsicologo.id_usuario,
                        fecha_hora = DateTime.Now,
                        motivo_consulta = motivoConsulta.Trim(),
                        observacion_notas = string.IsNullOrWhiteSpace(observacionNotas) ? null : observacionNotas.Trim(),
                        estado_atencion = string.IsNullOrWhiteSpace(estadoAtencion) ? "Pendiente" : estadoAtencion.Trim()
                    };

                    dc.atenciones_psicologia.InsertOnSubmit(nueva);
                    dc.SubmitChanges();

                    return new RespuestaTransaccion(true, "Atención psicológica registrada exitosamente mediante LINQ to SQL.");
                }
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error al registrar atención psicológica en BD: " + ex.Message);
            }
        }

        public RespuestaTransaccion ActualizarEstadoAtencion(int idAtencionPsico, string nuevoEstado, string nuevasNotas)
        {
            try
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    var reg = dc.atenciones_psicologia.FirstOrDefault(a => a.id_atencion_psico == idAtencionPsico);
                    if (reg == null)
                    {
                        return new RespuestaTransaccion(false, "No se encontró el registro de atención psicológica.");
                    }

                    reg.estado_atencion = nuevoEstado;
                    if (!string.IsNullOrWhiteSpace(nuevasNotas))
                    {
                        reg.observacion_notas = nuevasNotas.Trim();
                    }
                    dc.SubmitChanges();
                    return new RespuestaTransaccion(true, "Estado de la atención psicológica actualizado a '" + nuevoEstado + "'.");
                }
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error al actualizar atención psicológica: " + ex.Message);
            }
        }
    }
}
