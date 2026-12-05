using System;
using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace bancouh1.Presentacion
{
    // Lo que se repetía en el code-behind de cada catálogo (Entero, Fecha, Ejecutar, Mensaje).
    public abstract class CatalogoBase : PaginaSegura
    {
        private const string MensajeBD = "No se pudo completar la operación. Revise la conexión, los identificadores y las relaciones.";

        public string Mensaje { get; set; } = "";
        public DataTable Tabla { get; set; }

        // Cada catálogo indica cómo consultar sus registros (su llamada a *_CL.Mostrar...)
        protected abstract DataTable Consultar();

        // Nombre de la columna llave, para el enlace "Seleccionar" de la tabla
        public abstract string Llave { get; }

        // Un campo vacío llega como null; se trata igual que un texto inválido.
        protected static int Entero(string s)
        {
            if (s == null) throw new FormatException();
            int n = int.Parse(s);
            if (n <= 0) throw new FormatException();
            return n;
        }

        protected static DateTime Fecha(string s)
        {
            if (s == null) throw new FormatException();
            return DateTime.ParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        protected static string Texto(string s, int max)
        {
            if (string.IsNullOrWhiteSpace(s) || s.Length > max) throw new FormatException();
            return s.Trim();
        }

        protected static string FechaTexto(object valor)
        {
            return valor == DBNull.Value ? "" : Convert.ToDateTime(valor).ToString("yyyy-MM-dd");
        }

        // Mismos mensajes que el proyecto original. Al terminar deja la tabla cargada
        // (si la acción ya la cargó, no la consulta de nuevo).
        protected void Ejecutar(Action accion)
        {
            Mensaje = "";
            try
            {
                accion();
            }
            catch (FormatException) { Mensaje = "Revise los campos, identificadores y fechas."; }
            catch (OverflowException) { Mensaje = "Identificador fuera de rango."; }
            catch (SqlException) { Mensaje = MensajeBD; }

            try
            {
                if (Tabla == null) Tabla = Consultar();
            }
            catch (SqlException)
            {
                Mensaje = MensajeBD;
            }
        }
    }
}
