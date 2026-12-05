using System;
using System.Data;
using bancouh1.Capa_Logica;
using Microsoft.AspNetCore.Mvc;

namespace bancouh1.Presentacion
{
    public class CatalogoEquiposModel : CatalogoBase
    {
        [BindProperty]
        public string EquipoID { get; set; }
        [BindProperty]
        public string TipoEquipo { get; set; }
        [BindProperty]
        public string Modelo { get; set; }
        [BindProperty]
        public string UsuarioID { get; set; }

        public override string Llave => "EquipoID";
        protected override DataTable Consultar() => Equipos_CL.MostrarEquipos();

        public void OnGet() => Ejecutar(() => { });

        public void OnPostConsultar() => Ejecutar(() => { });

        public void OnGetSeleccionar(int id) => Ejecutar(() =>
        {
            Tabla = Consultar();
            foreach (DataRow row in Tabla.Rows)
            {
                if (!Equals(row["EquipoID"], id)) continue;
                EquipoID = Convert.ToString(row["EquipoID"]);
                TipoEquipo = Convert.ToString(row["TipoEquipo"]);
                Modelo = Convert.ToString(row["Modelo"]);
                UsuarioID = Convert.ToString(row["UsuarioID"]);
                break;
            }
        });

        public void OnPostAgregar() => Ejecutar(() =>
        {
            var tipoEquipo = Texto(TipoEquipo, 100);
            var modelo = Texto(Modelo, 100);
            int n = Equipos_CL.AgregarEquipo(Entero(EquipoID), tipoEquipo, modelo, Entero(UsuarioID));
            Mensaje = n == 0 ? "Sin cambios." : "Registro agregado.";
        });

        public void OnPostActualizar() => Ejecutar(() =>
        {
            var tipoEquipo = Texto(TipoEquipo, 100);
            var modelo = Texto(Modelo, 100);
            int n = Equipos_CL.ActualizarEquipo(Entero(EquipoID), tipoEquipo, modelo, Entero(UsuarioID));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro actualizado.";
        });

        public void OnPostEliminar() => Ejecutar(() =>
        {
            int n = Equipos_CL.EliminarEquipo(Entero(EquipoID));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro eliminado.";
        });
    }
}
