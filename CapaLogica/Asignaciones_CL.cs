using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class Asignaciones_CL
    {
        public static DataTable MostrarAsignaciones()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ConsultarAsignaciones", conn))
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

        public static int AgregarAsignacion(int asignacionId, int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("AgregarAsignacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@AsignacionID", SqlDbType.Int).Value = asignacionId;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionId;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnicoId;
                    cmd.Parameters.Add("@FechaAsignacion", SqlDbType.Date).Value = fechaAsignacion.Date;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ActualizarAsignacion(int asignacionId, int reparacionId, int tecnicoId, DateTime fechaAsignacion)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("ModificarAsignacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@AsignacionID", SqlDbType.Int).Value = asignacionId;
                    cmd.Parameters.Add("@ReparacionID", SqlDbType.Int).Value = reparacionId;
                    cmd.Parameters.Add("@TecnicoID", SqlDbType.Int).Value = tecnicoId;
                    cmd.Parameters.Add("@FechaAsignacion", SqlDbType.Date).Value = fechaAsignacion.Date;
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int EliminarAsignacion(int asignacionId)
        {
            using (SqlConnection conn = DBconn.obtenerConexion())
            {
                using (SqlCommand cmd = new SqlCommand("EliminarAsignacion", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@AsignacionID", SqlDbType.Int).Value = asignacionId;
                    return cmd.ExecuteNonQuery();
                }
            }
        }
    }
}