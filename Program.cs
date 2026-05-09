using Microsoft.EntityFrameworkCore;
using RestoManager_MariamGafsi_InesGardabbou.Models.RestosModel;

var builder = WebApplication.CreateBuilder(args);

// Enregistrement du DbContext comme service
builder.Services.AddDbContext<RestosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RestosConnection")));

builder.Services.AddControllersWithViews();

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

// Action de démarrage : ProprietairesController/Index
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Proprietaires}/{action=Index}/{id?}");



app.Run();