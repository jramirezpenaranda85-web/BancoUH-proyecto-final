using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Http;

namespace bancouh1.Presentacion
{
    // Equivale a PaginaSegura de Web Forms: si no hay sesión iniciada, manda al Login.
    public abstract class PaginaSegura : PageModel
    {
        public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            if (HttpContext.Session.GetInt32("AccesoID") == null)
            {
                context.Result = RedirectToPage("/Login");
                return;
            }
            base.OnPageHandlerExecuting(context);
        }
    }
}
