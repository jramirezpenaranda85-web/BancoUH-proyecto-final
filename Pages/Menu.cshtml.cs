namespace bancouh1.Presentacion
{
    public class MenuModel : PaginaSegura
    {
        public string Nombre { get; set; } = "";

        public void OnGet()
        {
            Nombre = HttpContext.Session.GetString("Nombre") ?? "";
        }
    }
}
