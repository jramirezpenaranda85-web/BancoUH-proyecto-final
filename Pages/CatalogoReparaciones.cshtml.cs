using System;
using System.Data;
using bancouh1.Capa_Logica;
using Microsoft.AspNetCore.Mvc;

namespace bancouh1.Presentacion
{
    public class CatalogoReparacionesModel : CatalogoBase
    {
        static readonly string[] Estados = { "Pendiente", "Iniciada", "Completada", "Cancelada" };

        [BindProperty]
        public string ReparacionID { get; set; }
        [BindProperty]
        public string EquipoID { get; set; }
        [BindProperty]
        public string FechaSolicitud { get; set; }
        [BindProperty]
        public string Estado { get; set; } = "Pendiente";

        public override string Llave => "ReparacionID";
        protected override DataTable Consultar() => Reparaciones_CL.MostrarReparaciones();

        public void OnGet() => Ejecutar(() => { });

        public void OnPostConsultar() => Ejecutar(() => { });

        public void OnGetSeleccionar(int id) => Ejecutar(() =>
        {
            Tabla = Consultar();
            foreach (DataRow row in Tabla.Rows)
            {
                if (!Equals(row["ReparacionID"], id)) continue;
                ReparacionID = Convert.ToString(row["ReparacionID"]);
                EquipoID = Convert.ToString(row["EquipoID"]);
                FechaSolicitud = FechaTexto(row["FechaSolicitud"]);
                Estado = Convert.ToString(row["Estado"]);
                break;
            }
        });

        public void OnPostAgregar() => Ejecutar(() =>
        {
            if (!Estados.Contains(Estado)) throw new FormatException();
            var estado = Estado;
            int n = Reparaciones_CL.AgregarReparacion(Entero(ReparacionID), Entero(EquipoID), Fecha(FechaSolicitud), estado);
            Mensaje = n == 0 ? "Sin cambios." : "Registro agregado.";
        });

        public void OnPostActualizar() => Ejecutar(() =>
        {
            if (!Estados.Contains(Estado)) throw new FormatException();
            var estado = Estado;
            int n = Reparaciones_CL.ActualizarReparacion(Entero(ReparacionID), Entero(EquipoID), Fecha(FechaSolicitud), estado);
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro actualizado.";
        });

        public void OnPostEliminar() => Ejecutar(() =>
        {
            int n = Reparaciones_CL.EliminarReparacion(Entero(ReparacionID));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro eliminado.";
        });
    }
}
