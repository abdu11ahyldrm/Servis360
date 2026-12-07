using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servis360.Web.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor(
        (_, field) => $"{field} için geçerli bir değer girin.");
});

var connection = builder.Configuration.GetConnectionString("Servis360");
builder.Services.AddDbContext<ServisDbContext>(options => options.UseNpgsql(connection));

var app = builder.Build();
app.UseExceptionHandler("/Dashboard/Error");
app.UseStatusCodePagesWithReExecute("/Dashboard/Status", "?code={0}");
app.UseStaticFiles();
app.UseRouting();
if (string.IsNullOrWhiteSpace(connection))
{
    app.Use(async (context, next) =>
    {
        if (context.Request.RouteValues["controller"] is string controller
            && (controller.Equals("Customers", StringComparison.OrdinalIgnoreCase)
                || controller.Equals("Vehicles", StringComparison.OrdinalIgnoreCase)))
        {
            context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return;
        }

        await next(context);
    });
}
// Şema değişiklikleri sürümlenmiş SQL betikleri üzerinden uygulanır.
app.MapControllerRoute("default", "{controller=Dashboard}/{action=Index}/{id:long?}");
app.Run();
