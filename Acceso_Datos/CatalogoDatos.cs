using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Entidades;

namespace Acceso_Datos
{
    /// <summary>
    /// Acceso a datos de Catálogos Institucionales empleando LINQ to SQL y SqlHelper (Sesiones 08 y 09).
    /// Compatible con bd_instituto (tabla dbo.especialidad) y bd_istp_argentina (tabla dbo.carreras).
    /// </summary>
    public class CatalogoDatos
    {
        public List<Carrera> ListarCarreras()
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            // Si existe dbo.especialidad en bd_instituto, consultar mediante LINQ to SQL (Sesión 09)
            object existeEspecialidad = SqlHelper.ExecuteScalar(CommandType.Text, "SELECT OBJECT_ID('dbo.especialidad', 'U')");
            if (existeEspecialidad != null && existeEspecialidad != DBNull.Value)
            {
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    return (from esp in dc.especialidad
                            where esp.estado == "Activo"
                            orderby esp.nombre ascending
                            select new Carrera
                            {
                                IdCarrera = esp.id_especialidad,
                                Nombre = esp.nombre
                            }).ToList();
                }
            }

            // Fallback mediante SqlHelper si está conectado al esquema anterior dbo.carreras
            List<Carrera> lista = new List<Carrera>();
            DataTable dt = SqlHelper.ExecuteDataTable(CommandType.Text, "SELECT id_carrera, nombre FROM dbo.carreras ORDER BY nombre");
            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new Carrera
                {
                    IdCarrera = Convert.ToInt32(row["id_carrera"]),
                    Nombre = row["nombre"].ToString()
                });
            }
            return lista;
        }

        public List<Ciclo> ListarCiclos()
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            object existeCiclos = SqlHelper.ExecuteScalar(CommandType.Text, "SELECT OBJECT_ID('dbo.ciclos', 'U')");
            if (existeCiclos != null && existeCiclos != DBNull.Value)
            {
                List<Ciclo> lista = new List<Ciclo>();
                DataTable dt = SqlHelper.ExecuteDataTable(CommandType.Text, "SELECT id_ciclo, nombre FROM dbo.ciclos ORDER BY id_ciclo");
                foreach (DataRow row in dt.Rows)
                {
                    lista.Add(new Ciclo
                    {
                        IdCiclo = Convert.ToInt32(row["id_ciclo"]),
                        Nombre = row["nombre"].ToString()
                    });
                }
                if (lista.Count > 0) return lista;
            }

            return new List<Ciclo>
            {
                new Ciclo { IdCiclo = 1, Nombre = "I CICLO" },
                new Ciclo { IdCiclo = 2, Nombre = "II CICLO" },
                new Ciclo { IdCiclo = 3, Nombre = "III CICLO" },
                new Ciclo { IdCiclo = 4, Nombre = "IV CICLO" },
                new Ciclo { IdCiclo = 5, Nombre = "V CICLO" },
                new Ciclo { IdCiclo = 6, Nombre = "VI CICLO" }
            };
        }

        public List<Seccion> ListarSecciones()
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            object existeSecciones = SqlHelper.ExecuteScalar(CommandType.Text, "SELECT OBJECT_ID('dbo.secciones', 'U')");
            if (existeSecciones != null && existeSecciones != DBNull.Value)
            {
                List<Seccion> lista = new List<Seccion>();
                DataTable dt = SqlHelper.ExecuteDataTable(CommandType.Text, "SELECT id_seccion FROM dbo.secciones ORDER BY id_seccion");
                foreach (DataRow row in dt.Rows)
                {
                    lista.Add(new Seccion
                    {
                        IdSeccion = row["id_seccion"].ToString().Trim()
                    });
                }
                if (lista.Count > 0) return lista;
            }

            return new List<Seccion>
            {
                new Seccion { IdSeccion = "A" },
                new Seccion { IdSeccion = "B" },
                new Seccion { IdSeccion = "C" }
            };
        }
    }
}
