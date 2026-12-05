using System;
using System.Data;
using bancouh1.Capa_Logica;
using Microsoft.AspNetCore.Mvc;

namespace bancouh1.Presentacion
{
    public class CatalogoTecnicosModel : CatalogoBase
    {
        [BindProperty]
        public string TecnicoID { get; set; }
        [BindProperty]
        public string Nombre { get; set; }
        [BindProperty]
        public string Especialidad { get; set; }

        public override string Llave => "TecnicoID";
        protected override DataTable Consultar() => Tecnicos_CL.MostrarTecnicos();

        public void OnGet() => Ejecutar(() => { });

        public void OnPostConsultar() => Ejecutar(() => { });

        public void OnGetSeleccionar(int id) => Ejecutar(() =>
        {
            Tabla = Consultar();
            foreach (DataRow row in Tabla.Rows)
            {
                if (!Equals(row["TecnicoID"], id)) continue;
                TecnicoID = Convert.ToString(row["TecnicoID"]);
                Nombre = Convert.ToString(row["Nombre"]);
                Especialidad = Convert.ToString(row["Especialidad"]);
                break;
            }
        });

        public void OnPostAgregar() => Ejecutar(() =>
        {
            var nombre = Texto(Nombre, 100);
            var especialidad = Texto(Especialidad, 100);
            int n = Tecnicos_CL.AgregarTecnico(Entero(TecnicoID), nombre, especialidad);
            Mensaje = n == 0 ? "Sin cambios." : "Registro agregado.";
        });

        public void OnPostActualizar() => Ejecutar(() =>
        {
            var nombre = Texto(Nombre, 100);
            var especialidad = Texto(Especialidad, 100);
            int n = Tecnicos_CL.ActualizarTecnico(Entero(TecnicoID), nombre, especialidad);
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro actualizado.";
        });

        public void OnPostEliminar() => Ejecutar(() =>
        {
            int n = Tecnicos_CL.EliminarTecnico(Entero(TecnicoID));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro eliminado.";
        });
    }
}
