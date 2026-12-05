using System;
using System.Data;
using bancouh1.Capa_Logica;
using Microsoft.AspNetCore.Mvc;

namespace bancouh1.Presentacion
{
    public class CatalogoUsuariosModel : CatalogoBase
    {
        [BindProperty]
        public string UsuarioID { get; set; }
        [BindProperty]
        public string Nombre { get; set; }
        [BindProperty]
        public string CorreoElectronico { get; set; }
        [BindProperty]
        public string Telefono { get; set; }

        public override string Llave => "UsuarioID";
        protected override DataTable Consultar() => Usuarios_CL.MostrarUsuarios();

        public void OnGet() => Ejecutar(() => { });

        public void OnPostConsultar() => Ejecutar(() => { });

        public void OnGetSeleccionar(int id) => Ejecutar(() =>
        {
            Tabla = Consultar();
            foreach (DataRow row in Tabla.Rows)
            {
                if (!Equals(row["UsuarioID"], id)) continue;
                UsuarioID = Convert.ToString(row["UsuarioID"]);
                Nombre = Convert.ToString(row["Nombre"]);
                CorreoElectronico = Convert.ToString(row["CorreoElectronico"]);
                Telefono = Convert.ToString(row["Telefono"]);
                break;
            }
        });

        public void OnPostAgregar() => Ejecutar(() =>
        {
            var nombre = Texto(Nombre, 100);
            var correoElectronico = Texto(CorreoElectronico, 100);
            var telefono = Texto(Telefono, 20);
            int n = Usuarios_CL.AgregarUsuario(Entero(UsuarioID), nombre, correoElectronico, telefono);
            Mensaje = n == 0 ? "Sin cambios." : "Registro agregado.";
        });

        public void OnPostActualizar() => Ejecutar(() =>
        {
            var nombre = Texto(Nombre, 100);
            var correoElectronico = Texto(CorreoElectronico, 100);
            var telefono = Texto(Telefono, 20);
            int n = Usuarios_CL.ActualizarUsuario(Entero(UsuarioID), nombre, correoElectronico, telefono);
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro actualizado.";
        });

        public void OnPostEliminar() => Ejecutar(() =>
        {
            int n = Usuarios_CL.EliminarUsuario(Entero(UsuarioID));
            Mensaje = n == 0 ? "No se encontró el registro." : "Registro eliminado.";
        });
    }
}
