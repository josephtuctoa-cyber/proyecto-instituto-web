using System;
using System.Data;
using System.Linq;

namespace Acceso_Datos
{
    /// <summary>
    /// Inicializador automático e idempotente de datos semilla para bd_instituto.
    /// Si el usuario restaura directamente bd_instituto.bak (que solo trae los roles y el usuario 12345678 con clave NULL),
    /// esta clase asegura que existan las especialidades, medicamentos de botica, almacenes, ambientes, bienes,
    /// usuarios de prueba (Administrador, Docente, Enfermería, Psicología, Alumno) y atenciones iniciales.
    /// </summary>
    public static class DatabaseInitializer
    {
        private static bool _inicializado = false;
        private static readonly object _lock = new object();

        public static void AsegurarDatosIniciales()
        {
            if (_inicializado) return;
            lock (_lock)
            {
                if (_inicializado) return;
                try
                {
                    object existeTablaUsuarios = SqlHelper.ExecuteScalar(
                        CommandType.Text,
                        "SELECT OBJECT_ID('dbo.usuarios', 'U')");

                    if (existeTablaUsuarios == null || existeTablaUsuarios == DBNull.Value)
                    {
                        _inicializado = true;
                        return;
                    }

                    using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                    {
                        // 1. Asegurar especialidades oficiales (Sesión 09)
                        if (!dc.especialidad.Any())
                        {
                            string[] especialidades = new[]
                            {
                                "COMPUTACIÓN E INFORMÁTICA",
                                "DESARROLLO DE SISTEMAS DE INFORMACIÓN",
                                "CONTABILIDAD",
                                "ADMINISTRACIÓN DE EMPRESAS",
                                "GESTIÓN ADMINISTRATIVA"
                            };
                            foreach (string esp in especialidades)
                            {
                                dc.especialidad.InsertOnSubmit(new especialidad
                                {
                                    nombre = esp,
                                    estado = "Activo"
                                });
                            }
                            dc.SubmitChanges();
                        }

                        // 2. Asegurar clave para el usuario semilla 12345678 de bd_instituto.bak y rol Administrador
                        var usr123 = dc.usuarios.FirstOrDefault(u => u.dni_login == "12345678");
                        if (usr123 != null && string.IsNullOrEmpty(usr123.clave_cifrada))
                        {
                            usr123.clave_cifrada = "123456";
                            dc.SubmitChanges();
                        }

                        // Asegurar cuentas de demostración por rol (contraseña: 123456)
                        CrearUsuarioDemoSiNoExiste(dc, "00000001", "Carlos Alberto", "Mendoza Quispe", "admin@istpargentina.edu.pe", "123456", "Administrador");
                        CrearUsuarioDemoSiNoExiste(dc, "10203040", "Gina", "Huertas Camacho", "gina.huertas@istpargentina.edu.pe", "123456", "Docente");
                        CrearUsuarioDemoSiNoExiste(dc, "09876543", "Carmen Rosa", "Vega Palacios", "topico@istpargentina.edu.pe", "123456", "Enfermería (Tópico)");
                        CrearUsuarioDemoSiNoExiste(dc, "45612378", "Roberto", "Sánchez Díaz", "psicologia@istpargentina.edu.pe", "123456", "Psicología");
                        CrearUsuarioDemoSiNoExiste(dc, "72345678", "María Fernanda", "Rojas Castillo", "72345678@istpargentina.edu.pe", "123456", "Alumno");
                        CrearUsuarioDemoSiNoExiste(dc, "74859612", "Luis Ángel", "Paredes Flores", "74859612@istpargentina.edu.pe", "123456", "Alumno");

                        // 3. Asegurar medicamentos en botica_medicamentos
                        if (!dc.botica_medicamentos.Any())
                        {
                            dc.botica_medicamentos.InsertOnSubmit(new botica_medicamentos
                            {
                                nombre = "Paracetamol 500mg",
                                presentacion = "Tableta Blíster x 10",
                                stock_actual = 120,
                                fecha_vencimiento = DateTime.Today.AddMonths(18),
                                estado = "Disponible"
                            });
                            dc.botica_medicamentos.InsertOnSubmit(new botica_medicamentos
                            {
                                nombre = "Ibuprofeno 400mg",
                                presentacion = "Tableta Recubierta",
                                stock_actual = 85,
                                fecha_vencimiento = DateTime.Today.AddMonths(14),
                                estado = "Disponible"
                            });
                            dc.botica_medicamentos.InsertOnSubmit(new botica_medicamentos
                            {
                                nombre = "Loratadina 10mg",
                                presentacion = "Tableta Antihistamínica",
                                stock_actual = 45,
                                fecha_vencimiento = DateTime.Today.AddMonths(12),
                                estado = "Disponible"
                            });
                            dc.botica_medicamentos.InsertOnSubmit(new botica_medicamentos
                            {
                                nombre = "Bismutol / Subsalicilato",
                                presentacion = "Suspensión Oral 150ml",
                                stock_actual = 15,
                                fecha_vencimiento = DateTime.Today.AddMonths(2),
                                estado = "Por vencer"
                            });
                            dc.botica_medicamentos.InsertOnSubmit(new botica_medicamentos
                            {
                                nombre = "Alcohol Medicinal 70°",
                                presentacion = "Frasco 500ml",
                                stock_actual = 30,
                                fecha_vencimiento = DateTime.Today.AddMonths(24),
                                estado = "Disponible"
                            });
                            dc.SubmitChanges();
                        }

                        // 4. Asegurar almacenes, ambientes y bienes si están vacíos
                        var primeraEsp = dc.especialidad.FirstOrDefault();
                        if (primeraEsp != null && !dc.almacen.Any())
                        {
                            almacen alm = new almacen
                            {
                                id_especialidad = primeraEsp.id_especialidad,
                                nombre = "Almacén Central de Cómputo y Redes",
                                ubicacion = "Pabellón A - Piso 2 (Av. Alfonso Ugarte)",
                                responsable = "Ing. Jorge Luis Ramírez",
                                estado = "Activo"
                            };
                            dc.almacen.InsertOnSubmit(alm);

                            ambiente amb1 = new ambiente
                            {
                                id_especialidad = primeraEsp.id_especialidad,
                                nombre = "Laboratorio de Desarrollo de Software 301",
                                estado = "Activo"
                            };
                            ambiente amb2 = new ambiente
                            {
                                id_especialidad = primeraEsp.id_especialidad,
                                nombre = "Laboratorio de Redes y Servidores 302",
                                estado = "Activo"
                            };
                            dc.ambiente.InsertOnSubmit(amb1);
                            dc.ambiente.InsertOnSubmit(amb2);
                            dc.SubmitChanges();

                            bien b1 = new bien
                            {
                                id_almacen = alm.id_almacen,
                                cbi = "CBI-2026-0001",
                                descripcion = "Estación de Trabajo Core i7 16GB RAM SSD 512GB",
                                tipo_bien = "Equipo de Cómputo",
                                marca = "HP",
                                modelo = "ProDesk 400 G9",
                                serie = "PE-HP400G9-001",
                                procedencia = "MINEDU / DRELM",
                                fecha_ingreso = DateTime.Today.AddMonths(-6),
                                estado = "Bueno",
                                observacion = "Asignado a Lab 301 - Puesto Docente"
                            };
                            bien b2 = new bien
                            {
                                id_almacen = alm.id_almacen,
                                cbi = "CBI-2026-0002",
                                descripcion = "Proyector Multimedia Láser Full HD 4000 Lúmenes",
                                tipo_bien = "Equipo Audiovisual",
                                marca = "Epson",
                                modelo = "PowerLite L200W",
                                serie = "PE-EPSON-042",
                                procedencia = "Recursos Propios IESTPA",
                                fecha_ingreso = DateTime.Today.AddMonths(-4),
                                estado = "En reparación",
                                observacion = "Falla intermitente en conector HDMI"
                            };
                            dc.bien.InsertOnSubmit(b1);
                            dc.bien.InsertOnSubmit(b2);
                            dc.SubmitChanges();

                            var usrDocente = dc.usuarios.FirstOrDefault(u => u.dni_login == "10203040") ?? dc.usuarios.First();
                            var usrAdmin = dc.usuarios.FirstOrDefault(u => u.dni_login == "00000001") ?? dc.usuarios.First();

                            if (!dc.incidencias.Any())
                            {
                                dc.incidencias.InsertOnSubmit(new incidencias
                                {
                                    id_bien = b2.id_bien,
                                    reportador_id = usrDocente.id_usuario,
                                    tecnico_id = usrAdmin.id_usuario,
                                    fecha_reporte = DateTime.Now.AddDays(-2),
                                    tipo_falla = "Sin señal de video HDMI",
                                    gravedad = "Alta",
                                    descripcion = "El proyector enciende pero parpadea al conectar la laptop del docente en el Lab 301.",
                                    solucion_aplicada = "Revisión de placa de video y reemplazo de cable HDMI certificado.",
                                    estado = "En diagnóstico"
                                });
                            }

                            if (!dc.requerimientos.Any())
                            {
                                dc.requerimientos.InsertOnSubmit(new requerimientos
                                {
                                    solicitante_id = usrDocente.id_usuario,
                                    tecnico_id = usrAdmin.id_usuario,
                                    id_ambiente = amb1.id_ambiente,
                                    tipo_servicio = "Instalación de Software",
                                    prioridad = "Alta",
                                    descripcion = "Actualización de Visual Studio 2022 y SQL Server Management Studio en 25 equipos del Lab 301.",
                                    fecha_solicitud = DateTime.Now.AddDays(-1),
                                    estado = "En revisión",
                                    observacion_resolucion = "Programado para mantenimiento preventivo del viernes."
                                });
                            }
                            dc.SubmitChanges();
                        }

                        // 5. Asegurar atenciones iniciales de Tópico y Psicología
                        var personaAlumno1 = dc.personas.FirstOrDefault(p => p.numero_documento == "72345678") ?? dc.personas.First();
                        var personaAlumno2 = dc.personas.FirstOrDefault(p => p.numero_documento == "74859612") ?? personaAlumno1;
                        var usrTopico = dc.usuarios.FirstOrDefault(u => u.dni_login == "09876543") ?? dc.usuarios.First();
                        var usrPsico = dc.usuarios.FirstOrDefault(u => u.dni_login == "45612378") ?? dc.usuarios.First();
                        var medParacetamol = dc.botica_medicamentos.FirstOrDefault();

                        if (!dc.atenciones_topico.Any())
                        {
                            dc.atenciones_topico.InsertOnSubmit(new atenciones_topico
                            {
                                persona_id = personaAlumno1.id_persona,
                                atendido_por_id = usrTopico.id_usuario,
                                fecha_hora = DateTime.Now.AddHours(-5),
                                motivo = "Cefalea tensional y malestar general durante sesión de laboratorio",
                                medicamento_id = medParacetamol != null ? (int?)medParacetamol.id_medicamento : null,
                                es_alergico = false,
                                detalle_alergia = null,
                                seguro_salud = "SIS",
                                observacion = "[COMPUTACIÓN E INFORMÁTICA | V CICLO | A] Reposo de 20 minutos en tópico y control de presión arterial normal (110/70)."
                            });
                            dc.atenciones_topico.InsertOnSubmit(new atenciones_topico
                            {
                                persona_id = personaAlumno2.id_persona,
                                atendido_por_id = usrTopico.id_usuario,
                                fecha_hora = DateTime.Now.AddHours(-2),
                                motivo = "Contusión leve en muñeca derecha",
                                medicamento_id = medParacetamol != null ? (int?)medParacetamol.id_medicamento : null,
                                es_alergico = true,
                                detalle_alergia = "Alergia a la Penicilina y AINEs fuertes",
                                seguro_salud = "ESSALUD",
                                observacion = "[CONTABILIDAD | III CICLO | B] Aplicación de compresa fría y vendaje elástico preventivo."
                            });
                            dc.SubmitChanges();
                        }

                        if (!dc.atenciones_psicologia.Any())
                        {
                            dc.atenciones_psicologia.InsertOnSubmit(new atenciones_psicologia
                            {
                                persona_id = personaAlumno1.id_persona,
                                psicologo_id = usrPsico.id_usuario,
                                fecha_hora = DateTime.Now.AddDays(-1),
                                motivo_consulta = "Orientación vocacional y manejo de estrés por exámenes parciales",
                                observacion_notas = "Se brindaron pautas de organización del tiempo y técnicas de respiración diafragmática.",
                                estado_atencion = "En proceso"
                            });
                            dc.atenciones_psicologia.InsertOnSubmit(new atenciones_psicologia
                            {
                                persona_id = personaAlumno2.id_persona,
                                psicologo_id = usrPsico.id_usuario,
                                fecha_hora = DateTime.Now.AddHours(-3),
                                motivo_consulta = "Consejería de adaptación académica y trabajo en equipo",
                                observacion_notas = "Evolución favorable tras taller de habilidades blandas.",
                                estado_atencion = "Dado de Alta"
                            });
                            dc.SubmitChanges();
                        }
                    }
                    _inicializado = true;
                }
                catch
                {
                    // Si hay algún problema de permisos o esquema distinto, continuar sin bloquear la aplicación
                    _inicializado = true;
                }
            }
        }

        private static void CrearUsuarioDemoSiNoExiste(BD_InstitutoDataContext dc, string dni, string nombres, string apellidos, string correo, string clave, string nombreRol)
        {
            var per = dc.personas.FirstOrDefault(p => p.numero_documento == dni);
            if (per == null)
            {
                per = new personas
                {
                    tipo_documento = "DNI",
                    numero_documento = dni,
                    nombres = nombres,
                    apellidos = apellidos
                };
                dc.personas.InsertOnSubmit(per);
                dc.SubmitChanges();
            }

            var usr = dc.usuarios.FirstOrDefault(u => u.dni_login == dni || u.correo == correo);
            if (usr == null)
            {
                usr = new usuarios
                {
                    id_persona = per.id_persona,
                    dni_login = dni,
                    correo = correo,
                    clave_cifrada = clave,
                    estado = "Activo",
                    creado_el = DateTime.Now,
                    actualizado_el = DateTime.Now
                };
                dc.usuarios.InsertOnSubmit(usr);
                dc.SubmitChanges();
            }

            var rol = dc.roles.FirstOrDefault(r => r.nombre == nombreRol);
            if (rol == null)
            {
                rol = new roles
                {
                    nombre = nombreRol,
                    descripcion = "Rol institucional " + nombreRol,
                    estado = "Activo",
                    creado_el = DateTime.Now
                };
                dc.roles.InsertOnSubmit(rol);
                dc.SubmitChanges();
            }

            bool tieneRol = dc.usuarios_roles.Any(ur => ur.id_usuario == usr.id_usuario && ur.id_rol == rol.id_rol);
            if (!tieneRol)
            {
                dc.usuarios_roles.InsertOnSubmit(new usuarios_roles
                {
                    id_usuario = usr.id_usuario,
                    id_rol = rol.id_rol,
                    estado = "Activo",
                    fecha_asignacion = DateTime.Now
                });
                dc.SubmitChanges();
            }
        }
    }
}
