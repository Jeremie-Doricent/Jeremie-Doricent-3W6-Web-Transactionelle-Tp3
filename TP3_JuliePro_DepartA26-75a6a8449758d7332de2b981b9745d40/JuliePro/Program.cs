using JuliePro.Data;
using JuliePro.DataSeed;
using JuliePro.Services;
using JuliePro.Utility;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;


var builder = WebApplication.CreateBuilder(args);
#region Langues supportées
CultureInfo[] supportedCultures = new[]
  {
                new CultureInfo("en-US"),
                new CultureInfo("fr-CA")
 };
builder.Services.AddControllersWithViews()
    .AddViewLocalization()              // @Locals["..."] dans les vues
    .AddDataAnnotationsLocalization();  // [Display] et ErrorMessage des modèles
builder.Services.AddLocalization(options => options.ResourcesPath = "i18n");
#endregion

builder.Services.AddDbContext<JulieProDbContext>(opt => {
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
    opt.UseLazyLoadingProxies();
});

builder.Services.AddScoped<IJulieProDbContextSeed, JulieProDbContextSeedDev>();

builder.Services.AddScoped(typeof(IServiceBaseAsync<>), typeof(ServiceBaseEF<>));
builder.Services.AddScoped<TrainerService>();
builder.Services.AddScoped<CertificationService>();
builder.Services.AddScoped<RecordService>();
builder.Services.AddSingleton<IImageFileManager, ImageFileManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Langue de la requête (cookie choisi avec le commutateur, sinon en-US)
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en-US"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.UseAuthorization();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var scopeProvider = scope.ServiceProvider;
    try
    {
        var seed = scopeProvider.GetRequiredService<IJulieProDbContextSeed>();
        await seed.SeedAsync();

    }
    catch (Exception ex)
    {

        app.Logger.LogError(EventCode.ErrorDb, ex, ex.Message);
    }
}

app.Run();