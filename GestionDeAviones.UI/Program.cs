using GestionDeAviones.UI.Services;

var builder = WebApplication.CreateBuilder(args);

var apiUrl = builder.Configuration["ApiBaseUrl"];

builder.Services.AddControllersWithViews();

builder.Services.AddHttpClient<ServicioDeAvionesApi>(client =>
{
    client.BaseAddress = new Uri(apiUrl);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapFallback(context =>
{
    context.Response.Redirect("/GestionDeAviones");
    return Task.CompletedTask;
});

app.Run();