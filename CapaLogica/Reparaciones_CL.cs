using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Reparaciones_CL
    {
        public static DataTable MostrarReparaciones()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ConsultarReparaciones", conn))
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

        public static int AgregarReparacion(int reparacionId, int equipoId, DateTime fechaSolicitud, string estado)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("AgregarReparacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionId;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipoId;
                    cmd.Parameters.Add("@FechaSolicitud", SqlDbType.Date).Value = fechaSolicitud.Date;
                    cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 50).Value = estado;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ActualizarReparacion(int reparacionId, int equipoId, DateTime fechaSolicitud, string estado)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ModificarReparacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionId;
                    cmd.Parameters.Add("@EquipoID", SqlDbType.Int).Value = equipoId;
                    cmd.Parameters.Add("@FechaSolicitud", SqlDbType.Date).Value = fechaSolicitud.Date;
                    cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 50).Value = estado;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int EliminarReparacion(int reparacionId)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("EliminarReparacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionId;
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}