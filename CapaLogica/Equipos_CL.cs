using System.Data;
using Microsoft.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Equipos_CL
    {
        public static DataTable MostrarEquipos()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ConsultarEquipos", conn))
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

        public static int AgregarEquipo(int id, string tipo, string modelo, int usuario)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("AgregarEquipo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@TipoEquipo", SqlDbType.VarChar, 100).Value = tipo;
                    cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 100).Value = modelo;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuario;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ActualizarEquipo(int id, string tipo, string modelo, int usuario)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ModificarEquipo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@TipoEquipo", SqlDbType.VarChar, 100).Value = tipo;
                    cmd.Parameters.Add("@Modelo", SqlDbType.VarChar, 100).Value = modelo;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuario;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int EliminarEquipo(int id)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("EliminarEquipo", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = id;
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}