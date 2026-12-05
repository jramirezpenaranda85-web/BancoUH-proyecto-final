using System.Data;
using Microsoft.Data.SqlClient;
using bancouh1.CapaDatos;

namespace bancouh1.Capa_Logica
{
    public class AccesosSistema_CL
    {
        public static int AgregarAcceso(int accesoId, string nombre, string correoElectronico, string contrasenaHash)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("AgregarAcceso", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@AccesoID", SqlDbType.Int).Value = accesoId;
                    cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100).Value = correoElectronico;
                    cmd.Parameters.Add("@ContrasenaHash", SqlDbType.VarChar, 255).Value = contrasenaHash;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static Cls_AccesosSistema ObtenerCredenciales(string correoElectronico)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ObtenerCredenciales", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@CorreoElectronico", SqlDbType.VarChar, 100).Value = correoElectronico;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Cls_AccesosSistema(
                                (int)reader["AccesoID"],
                                reader["Nombre"].ToString(),
                                reader["CorreoElectronico"].ToString(),
                                reader["ContrasenaHash"].ToString()
                            );
                        }
                    }
                }
            }
            return null;
        }
    }
}