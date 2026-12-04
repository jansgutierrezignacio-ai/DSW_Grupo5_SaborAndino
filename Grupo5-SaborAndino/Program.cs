using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Grupo5_SaborAndino.Data;
using System.Globalization;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<SaborAndinoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

var culturaPeru = new CultureInfo("es-PE");
culturaPeru.NumberFormat.NumberDecimalSeparator = ".";
culturaPeru.NumberFormat.NumberGroupSeparator = ",";
culturaPeru.NumberFormat.CurrencyDecimalSeparator = ".";
culturaPeru.NumberFormat.CurrencyGroupSeparator = ",";

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culturaPeru),
    SupportedCultures = new List<CultureInfo> { culturaPeru },
    SupportedUICultures = new List<CultureInfo> { culturaPeru }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();