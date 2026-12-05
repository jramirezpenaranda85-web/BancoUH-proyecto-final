using System.Data;
using Microsoft.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Tecnicos_CL
    {
        public static DataTable MostrarTecnicos()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ConsultarTecnicos", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(tabla);
                    }
                }
            }
            return tabla;
        }

        public static int AgregarTecnico(int id, string nombre, string especialidad)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("AgregarTecnico", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 100).Value = especialidad;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ActualizarTecnico(int id, string nombre, string especialidad)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ModificarTecnico", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 100).Value = especialidad;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int EliminarTecnico(int id)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("EliminarTecnico", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = id;
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}