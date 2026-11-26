using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    /// <summary>
    /// SESIÓN 08: Librerías de Terceros para Acceso a Datos (Microsoft Data Access Application Block - SqlHelper).
    /// Encapsula la creación de conexiones, comandos, parámetros y ejecución de consultas ADO.NET
    /// reduciendo el código repetitivo y previniendo fugas de conexiones e inyección SQL.
    /// </summary>
    public static class SqlHelper
    {
        public static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
            }
        }

        private static void AttachParameters(SqlCommand command, SqlParameter[] commandParameters)
        {
            if (command == null) throw new ArgumentNullException(nameof(command));
            if (commandParameters != null)
            {
                foreach (SqlParameter p in commandParameters)
                {
                    if (p != null)
                    {
                        if ((p.Direction == ParameterDirection.InputOutput || p.Direction == ParameterDirection.Input) && p.Value == null)
                        {
                            p.Value = DBNull.Value;
                        }
                        command.Parameters.Add(p);
                    }
                }
            }
        }

        private static void PrepareCommand(SqlCommand command, SqlConnection connection, SqlTransaction transaction, CommandType commandType, string commandText, SqlParameter[] commandParameters)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();
            }

            command.Connection = connection;
            command.CommandText = commandText;
            if (transaction != null)
            {
                command.Transaction = transaction;
            }
            command.CommandType = commandType;

            if (commandParameters != null)
            {
                AttachParameters(command, commandParameters);
            }
        }

        public static int ExecuteNonQuery(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    PrepareCommand(cmd, connection, null, commandType, commandText, commandParameters);
                    int retval = cmd.ExecuteNonQuery();
                    cmd.Parameters.Clear();
                    return retval;
                }
            }
        }

        public static int ExecuteNonQuery(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            return ExecuteNonQuery(ConnectionString, commandType, commandText, commandParameters);
        }

        public static int ExecuteNonQuery(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (transaction == null) throw new ArgumentNullException(nameof(transaction));
            using (SqlCommand cmd = new SqlCommand())
            {
                PrepareCommand(cmd, transaction.Connection, transaction, commandType, commandText, commandParameters);
                int retval = cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();
                return retval;
            }
        }

        public static DataSet ExecuteDataset(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    PrepareCommand(cmd, connection, null, commandType, commandText, commandParameters);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataSet ds = new DataSet();
                        da.Fill(ds);
                        cmd.Parameters.Clear();
                        return ds;
                    }
                }
            }
        }

        public static DataSet ExecuteDataset(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            return ExecuteDataset(ConnectionString, commandType, commandText, commandParameters);
        }

        public static DataTable ExecuteDataTable(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            DataSet ds = ExecuteDataset(ConnectionString, commandType, commandText, commandParameters);
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        public static SqlDataReader ExecuteReader(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {
                SqlCommand cmd = new SqlCommand();
                PrepareCommand(cmd, connection, null, commandType, commandText, commandParameters);
                SqlDataReader dataReader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                cmd.Parameters.Clear();
                return dataReader;
            }
            catch
            {
                connection.Close();
                throw;
            }
        }

        public static SqlDataReader ExecuteReader(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            return ExecuteReader(ConnectionString, commandType, commandText, commandParameters);
        }

        public static object ExecuteScalar(string connectionString, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand())
                {
                    PrepareCommand(cmd, connection, null, commandType, commandText, commandParameters);
                    object retval = cmd.ExecuteScalar();
                    cmd.Parameters.Clear();
                    return retval;
                }
            }
        }

        public static object ExecuteScalar(CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            return ExecuteScalar(ConnectionString, commandType, commandText, commandParameters);
        }

        public static object ExecuteScalar(SqlTransaction transaction, CommandType commandType, string commandText, params SqlParameter[] commandParameters)
        {
            if (transaction == null) throw new ArgumentNullException(nameof(transaction));
            using (SqlCommand cmd = new SqlCommand())
            {
                PrepareCommand(cmd, transaction.Connection, transaction, commandType, commandText, commandParameters);
                object retval = cmd.ExecuteScalar();
                cmd.Parameters.Clear();
                return retval;
            }
        }

        public static SqlParameter CreateParameter(string parameterName, object value)
        {
            return new SqlParameter(parameterName, value ?? DBNull.Value);
        }
    }

    /// <summary>
    /// SESIÓN 08: Patrón Enterprise Library (Data Access Application Block - DatabaseFactory / SqlDatabase).
    /// Provee la interfaz de alto nivel estilo Microsoft.Practices.EnterpriseLibrary.Data
    /// con GetSqlStringCommand, AddInParameter, ExecuteDataSet, ExecuteNonQuery y ExecuteScalar.
    /// </summary>
    public class EnterpriseDatabaseHelper
    {
        private readonly string _connectionString;

        public EnterpriseDatabaseHelper()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["conexionBD"].ConnectionString;
        }

        public EnterpriseDatabaseHelper(string connectionStringName)
        {
            _connectionString = ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString;
        }

        public static EnterpriseDatabaseHelper CreateDatabase(string name = "conexionBD")
        {
            return new EnterpriseDatabaseHelper(name);
        }

        public DbCommand GetSqlStringCommand(string query)
        {
            return new SqlCommand(query) { CommandType = CommandType.Text };
        }

        public DbCommand GetStoredProcCommand(string storedProcedureName)
        {
            return new SqlCommand(storedProcedureName) { CommandType = CommandType.StoredProcedure };
        }

        public void AddInParameter(DbCommand command, string name, DbType dbType, object value)
        {
            DbParameter param = command.CreateParameter();
            param.ParameterName = name;
            param.DbType = dbType;
            param.Direction = ParameterDirection.Input;
            param.Value = value ?? DBNull.Value;
            command.Parameters.Add(param);
        }

        public DataSet ExecuteDataSet(DbCommand command)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                command.Connection = cn;
                using (SqlDataAdapter da = new SqlDataAdapter((SqlCommand)command))
                {
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return ds;
                }
            }
        }

        public int ExecuteNonQuery(DbCommand command)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                command.Connection = cn;
                cn.Open();
                return command.ExecuteNonQuery();
            }
        }

        public object ExecuteScalar(DbCommand command)
        {
            using (SqlConnection cn = new SqlConnection(_connectionString))
            {
                command.Connection = cn;
                cn.Open();
                return command.ExecuteScalar();
            }
        }
    }
}
