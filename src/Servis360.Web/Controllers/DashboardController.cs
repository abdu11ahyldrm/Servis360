using Microsoft.AspNetCore.Mvc;

namespace Servis360.Web.Controllers;

public sealed class DashboardController(IConfiguration configuration) : Controller
{
    public IActionResult Index() => View(model: !string.IsNullOrWhiteSpace(configuration.GetConnectionString("Servis360")));

    [Route("Dashboard/Error")]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View("Message", "İşlem sırasında bir hata oluştu.");
    }

    [Route("Dashboard/Status")]
    public IActionResult Status(int code) => View("Message", code switch
    {
        404 => "Aradığınız kayıt veya sayfa bulunamadı.",
        503 => "Yönetim ekranlarını kullanmak için PostgreSQL bağlantısını yapılandırın.",
        _ => "İstek tamamlanamadı."
    });
}
