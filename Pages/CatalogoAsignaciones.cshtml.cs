using System;
using System.Data;
using bancouh1.Capa_Logica;
using Microsoft.AspNetCore.Mvc;

namespace bancouh1.Presentacion
{
    public class CatalogoAsignacionesModel : CatalogoBase
    {
        [BindProperty]
        public string AsignacionID { get; set; }
        [BindProperty]
        public string ReparacionID { get; set; }
        [BindProperty]
        public string TecnicoID { get; set; }
        [BindProperty]
        public string FechaAsignacion { get; set; }

        public override string Llave => "AsignacionID";
        protected override DataTable Consultar() => Asignaciones_CL.MostrarAsignaciones();

        public void OnGet() => Ejecutar(() => { });

        public void OnPostConsultar() => Ejecutar(() => { });

        public void OnGetSeleccionar(int id) => Ejecutar(() =>
        {
            Tabla = Consultar();
            foreach (DataRow row in Tabla.Rows)
            {
                if (!Equals(row["AsignacionID"], id)) continue;
                AsignacionID = Convert.ToString(row["AsignacionID"]);
                ReparacionID = Convert.ToString(row["ReparacionID"]);
                TecnicoID = Convert.ToString(row["TecnicoID"]);
                FechaAsignacion = FechaTexto(row["FechaAsignacion"]);
                break;
            }
        });

        public void OnPostAgregar() => Ejecutar(() =>
        {
            int n = Asignaciones_CL.AgregarAsignacion(Entero(AsignacionID), Entero(ReparacionID), Entero(TecnicoID), Fecha(FechaAsignacion));
            Mensaje = n == 0 ? "Sin cambios." : "Registro agregado.";
        });

        public void OnPostActualizar() => Ejecutar(() =>
        {
            int n = Asignaciones_CL.ActualizarAsignacion(Entero(AsignacionID), Entero(ReparacionID), Entero(TecnicoID), Fecha(FechaAsignacion));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro actualizado.";
        });

        public void OnPostEliminar() => Ejecutar(() =>
        {
            int n = Asignaciones_CL.EliminarAsignacion(Entero(AsignacionID));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro eliminado.";
        });
    }
}
