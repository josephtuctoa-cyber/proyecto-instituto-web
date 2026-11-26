using System;
using System.Data;
using System.Linq;
using Entidades;

namespace Acceso_Datos
{
    /// <summary>
    /// Acceso a datos de Personas empleando LINQ to SQL y SqlHelper (Sesiones 08 y 09).
    /// Compatible con bd_instituto (dbo.personas con numero_documento) y bd_istp_argentina.
    /// </summary>
    public class PersonaDatos
    {
        public Persona ObtenerPorDni(string dni)
        {
            DatabaseInitializer.AsegurarDatosIniciales();
            string dniLimpio = (dni ?? string.Empty).Trim();

            object tieneNumeroDoc = SqlHelper.ExecuteScalar(CommandType.Text, "SELECT COL_LENGTH('dbo.personas', 'numero_documento')");
            if (tieneNumeroDoc != null && tieneNumeroDoc != DBNull.Value)
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    var p = dc.personas.FirstOrDefault(x => x.numero_documento == dniLimpio);
                    if (p == null) return null;

                    return new Persona
                    {
                        IdPersona = p.id_persona,
                        Dni = p.numero_documento.Trim(),
                        Nombres = p.nombres,
                        Apellidos = p.apellidos,
                        IdCarrera = 1,
                        IdCiclo = 5,
                        IdSeccion = "A"
                    };
                }
            }

            DataTable dt = SqlHelper.ExecuteDataTable(
                CommandType.Text,
                "SELECT id_persona, dni, nombres, apellidos, id_carrera, id_ciclo, id_seccion FROM dbo.personas WHERE dni = @dni",
                SqlHelper.CreateParameter("@dni", dniLimpio));

            if (dt.Rows.Count == 0) return null;
            DataRow dr = dt.Rows[0];
            return new Persona
            {
                IdPersona = Convert.ToInt32(dr["id_persona"]),
                Dni = dr["dni"].ToString().Trim(),
                Nombres = dr["nombres"].ToString(),
                Apellidos = dr["apellidos"].ToString(),
                IdCarrera = Convert.ToInt32(dr["id_carrera"]),
                IdCiclo = Convert.ToInt32(dr["id_ciclo"]),
                IdSeccion = dr["id_seccion"].ToString().Trim()
            };
        }
    }
}
