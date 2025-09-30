using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class DatabaseHelper
{
    private static string connectionString = ConfigurationManager.ConnectionStrings["QuizDB"].ConnectionString;

    private static void AddParameters(SqlCommand cmd, SqlParameter[] parameters)
    {
        foreach (var param in parameters)
        {
            cmd.Parameters.Add(new SqlParameter(param.ParameterName, param.Value)
            {
                SqlDbType = param.SqlDbType,
                Direction = param.Direction,
                Size = param.Size,
                Precision = param.Precision,
                Scale = param.Scale
            });
        }
    }

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(connectionString);
    }

    public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    AddParameters(cmd, parameters);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }

    public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    AddParameters(cmd, parameters);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }

    public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
    {
        using (SqlConnection conn = GetConnection())
        {
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    AddParameters(cmd, parameters);
                }

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}
