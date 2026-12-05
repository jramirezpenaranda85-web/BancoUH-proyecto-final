using System;
using Microsoft.Data.SqlClient;

namespace bancouh1.Capa_Logica
{
    public class DBconn
    {
        // Program.cs la llena al arrancar con ConnectionStrings:conexion de appsettings.json
        // (antes se leía de Web.config con ConfigurationManager).
        public static string CadenaConexion { get; set; }

        public static SqlConnection obtenerConexion()
        {
            if (string.IsNullOrWhiteSpace(CadenaConexion))
            {
                throw new InvalidOperationException("No se encontró la cadena de conexión 'conexion' en appsettings.json.");
            }

            SqlConnection conexion = new SqlConnection(CadenaConexion);
            conexion.Open();
            return conexion;
        }
    }
}
