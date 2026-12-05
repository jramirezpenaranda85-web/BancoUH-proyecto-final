using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class DetallesReparacion_CL
    {
        public static DataTable MostrarDetallesReparacion()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ConsultarDetallesReparacion", conn))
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

        public static int AgregarDetalleReparacion(int detalleId, int reparacionId, string descripcion, DateTime fechaInicio, DateTime? fechaFin)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("AgregarDetalleReparacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DetalleID", SqlDbType.Int).Value = detalleId;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionId;
                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 500).Value = descripcion;
                    cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = fechaInicio.Date;
                    cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = fechaFin.HasValue ? (object)fechaFin.Value.Date : DBNull.Value;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ActualizarDetalleReparacion(int detalleId, int reparacionId, string descripcion, DateTime fechaInicio, DateTime? fechaFin)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ModificarDetalleReparacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DetalleID", SqlDbType.Int).Value = detalleId;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionId;
                    cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 500).Value = descripcion;
                    cmd.Parameters.Add("@FechaInicio", SqlDbType.Date).Value = fechaInicio.Date;
                    cmd.Parameters.Add("@FechaFin", SqlDbType.Date).Value = fechaFin.HasValue ? (object)fechaFin.Value.Date : DBNull.Value;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int EliminarDetalleReparacion(int detalleId)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("EliminarDetalleReparacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@DetalleID", SqlDbType.Int).Value = detalleId;
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}