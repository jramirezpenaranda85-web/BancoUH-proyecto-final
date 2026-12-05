using System;
using System.Data;
using bancouh1.Capa_Logica;
using Microsoft.AspNetCore.Mvc;

namespace bancouh1.Presentacion
{
    public class CatalogoDetallesReparacionModel : CatalogoBase
    {
        [BindProperty]
        public string DetalleID { get; set; }
        [BindProperty]
        public string ReparacionID { get; set; }
        [BindProperty]
        public string Descripcion { get; set; }
        [BindProperty]
        public string FechaInicio { get; set; }
        [BindProperty]
        public string FechaFin { get; set; }

        public override string Llave => "DetalleID";
        protected override DataTable Consultar() => DetallesReparacion_CL.MostrarDetallesReparacion();

        public void OnGet() => Ejecutar(() => { });

        public void OnPostConsultar() => Ejecutar(() => { });

        public void OnGetSeleccionar(int id) => Ejecutar(() =>
        {
            Tabla = Consultar();
            foreach (DataRow row in Tabla.Rows)
            {
                if (!Equals(row["DetalleID"], id)) continue;
                DetalleID = Convert.ToString(row["DetalleID"]);
                ReparacionID = Convert.ToString(row["ReparacionID"]);
                Descripcion = Convert.ToString(row["Descripcion"]);
                FechaInicio = FechaTexto(row["FechaInicio"]);
                FechaFin = FechaTexto(row["FechaFin"]);
                break;
            }
        });

        public void OnPostAgregar() => Ejecutar(() =>
        {
            var descripcion = Texto(Descripcion, 500);
            DateTime? fechaFin = string.IsNullOrWhiteSpace(FechaFin) ? null : Fecha(FechaFin);
            int n = DetallesReparacion_CL.AgregarDetalleReparacion(Entero(DetalleID), Entero(ReparacionID), descripcion, Fecha(FechaInicio), fechaFin);
            Mensaje = n == 0 ? "Sin cambios." : "Registro agregado.";
        });

        public void OnPostActualizar() => Ejecutar(() =>
        {
            var descripcion = Texto(Descripcion, 500);
            DateTime? fechaFin = string.IsNullOrWhiteSpace(FechaFin) ? null : Fecha(FechaFin);
            int n = DetallesReparacion_CL.ActualizarDetalleReparacion(Entero(DetalleID), Entero(ReparacionID), descripcion, Fecha(FechaInicio), fechaFin);
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro actualizado.";
        });

        public void OnPostEliminar() => Ejecutar(() =>
        {
            int n = DetallesReparacion_CL.EliminarDetalleReparacion(Entero(DetalleID));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro eliminado.";
        });
    }
}
