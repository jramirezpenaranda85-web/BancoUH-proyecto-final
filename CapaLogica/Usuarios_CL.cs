using System.Data;
using Microsoft.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Usuarios_CL
    {
        public static DataTable MostrarUsuarios()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ConsultarUsuarios", conn))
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

        public static int AgregarUsuario(int usuarioId, string nombre, string correoElectronico, string telefono)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("AgregarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuarioId;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100).Value = correoElectronico;
                    cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = telefono;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ActualizarUsuario(int usuarioId, string nombre, string correoElectronico, string telefono)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ModificarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuarioId;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100).Value = correoElectronico;
                    cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 20).Value = telefono;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int EliminarUsuario(int usuarioId)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("EliminarUsuario", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@UsuarioID", SqlDbType.Int).Value = usuarioId;
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}