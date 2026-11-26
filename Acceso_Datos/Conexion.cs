using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            string cadenaConexion = ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            return new SqlConnection(cadenaConexion);
        }
    }
}
