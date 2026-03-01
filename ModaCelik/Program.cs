using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Controller ve Razor Pages'ı dahil et
builder.Services.AddControllersWithViews(); // Bu satır, Controller ve Views kullanımını etkinleştirir.

var app = builder.Build();

// Statik dosyaların sunulabilmesi için gerekli ayar
app.UseStaticFiles(); // wwwroot içindeki statik dosyaların sunulmasını sağlar

// HTTPS yönlendirme (isteğe bağlı)
app.UseHttpsRedirection();

// Routing (Yönlendirme) ayarları
app.UseRouting();

// Controller yönlendirme ve action'lar
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); // HomeController ve Index action'ı varsayılan olarak çalışacak

// Eğer doğrudan index.html'e yönlendirme yapmak isterseniz
app.MapGet("/", () => Results.Redirect("/index.html"));
app.UseDefaultFiles(); // index.html gibi dosyaları otomatik bulur
app.UseStaticFiles();  // wwwroot klasörünü dışarı açar
app.Run();
