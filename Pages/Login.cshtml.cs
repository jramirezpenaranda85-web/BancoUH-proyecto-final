using bancouh1.Capa_Logica;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace bancouh1.Presentacion
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Correo { get; set; }

        [BindProperty]
        public string Contrasena { get; set; }

        public string Mensaje { get; set; } = "";

        public void OnGet()
        {
        }

        // Misma lógica del btnIngresar_Click original
        public IActionResult OnPost()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(Contrasena))
                {
                    Mensaje = "Complete ambos campos.";
                    return Page();
                }

                var acceso = AccesosSistema_CL.ObtenerCredenciales(Correo.Trim());
                if (acceso == null || !Seguridad.Verificar(Contrasena, acceso.ContrasenaHash))
                {
                    Mensaje = "Credenciales incorrectas.";
                    return Page();
                }

                HttpContext.Session.Clear();
                HttpContext.Session.SetInt32("AccesoID", acceso.AccesoID);
                HttpContext.Session.SetString("Nombre", acceso.Nombre);
                return RedirectToPage("/Menu");
            }
            catch (SqlException)
            {
                Mensaje = "No se pudo conectar con la base de datos.";
                return Page();
            }
        }
    }
}
