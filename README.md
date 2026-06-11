# Freelance İş Pazarı

ASP.NET Core MVC freelance iş pazarı platformu. Müşteriler ve yazılımcılar arasında proje bazlı çalışma imkanı.

## Özellikler
- Kullanıcı kayıt/giriş (Müşteri / Yazılımcı rolleri)
- İlan yayınlama, düzenleme, silme
- Sipariş verme ve takip
- Sipariş tamamlama ile bakiye transferi (transaction)
- Dashboard ile ilan arama ve filtreleme

## Teknolojiler
- ASP.NET Core MVC 9.0
- Entity Framework Core 9.0.15
- MySQL
- Bootstrap 5.3
- SweetAlert2

## Kurulum
1. `appsettings.json` içinde `DefaultConnection` bağlantı dizesini güncelleyin
2. Package Manager Console: `Update-Database`
3. `dotnet run`
