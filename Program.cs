using bancouh1.Capa_Logica;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Reemplaza a Session["AccesoID"] y Session["Nombre"] de Web Forms (20 minutos, como el Web.config original)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

DBconn.CadenaConexion = app.Configuration.GetConnectionString("conexion");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// Igual que Default.aspx: la raíz lleva al login
app.MapGet("/", () => Results.Redirect("/Login"));
app.MapRazorPages();

app.Run();
