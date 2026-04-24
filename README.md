# MovieApp 🎬

MovieApp, ASP.NET Core MVC mimarisi kullanılarak geliştirilmiş, modern ve dinamik bir film kataloglama uygulamasıdır. Kullanıcıların filmleri listeleyip inceleyebileceği, yöneticilerin ise filmleri ekleyip çıkarabileceği sade bir web sitesidir.

## Özellikler ✨

- **Film Listeleme (Müşteri Yüzü):** Kullanıcılar anasayfada popüler filmleri Bootstrap destekli şık bir grid (ızgara) yapısında kartlar halinde görebilir.
- **Detaylı Görünüm:** Kullanıcılar filmin detaylarına tıklayarak filmin konusunu (açıklamasını), vizyon tarihini, fiyatını ve türünü inceleyebilir.
- **Yönetim Paneli (Admin Dashboard):** Yöneticiler için özel olarak tasarlanmış tablo tabanlı bir yönetim paneli mevcuttur.
- **CRUD İşlemleri:** Admin panelinden sisteme yeni film eklenebilir, var olan filmlerin detayları (afiş, konu vb.) güncellenebilir veya filmler tamamen silinebilir.
- **Modern Tasarım:** Arayüzde tamamen Bootstrap 5 ve Bootstrap Icons kullanılmış, Navbar "Dark Mode" temasına uyarlanmıştır.

## Kullanılan Teknolojiler 🛠️

- **Backend:** C#, ASP.NET Core 9.0, MVC (Model-View-Controller)
- **Frontend:** HTML5, CSS3, Razor Pages, Bootstrap 5
- **Veritabanı:** SQLite & Entity Framework Core (Code-First yaklaşımı kullanılmıştır)

## Projeyi Çalıştırma Yönergesi 🚀

Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. **Gereksinimler:**
   - Bilgisayarınızda [.NET 9.0 SDK](https://dotnet.microsoft.com/download) yüklü olmalıdır.
   - VS Code, Visual Studio veya herhangi bir metin editörü.

2. **Projeyi Başlatma:**
   - Terminalinizi veya komut satırını projenin bulunduğu dizinde (`MovieApp` klasörü içinde) açın.
   - Veritabanının hazır olduğundan emin olmak için şu komutu çalıştırabilirsiniz (Proje zaten güncel durumdaysa atlanabilir):
     ```bash
     dotnet ef database update
     ```
   - Projeyi çalıştırmak için:
     ```bash
     dotnet run
     ```
   - Proje derlendikten sonra terminalde size gösterilecek olan `http://localhost:5037` veya `https://localhost:7068` adreslerinden birini tarayıcınıza yapıştırarak siteye girebilirsiniz.

## Proje Yapısı Hakkında Kısa Bilgi 📁

- `Models/Movie.cs`: Filmlerimizin veritabanı şablonudur (Adı, Türü, Açıklaması vb.)
- `Controllers/MoviesController.cs`: Müşterilerin anasayfaya erişmesini ve detayları okumasını sağlayan kontrolcüdür.
- `Controllers/AdminController.cs`: Sadece yöneticilere açık olan ve formlardan (Create, Edit) gelen verileri veritabanına işleyen kontrolcüdür.
- `Views/`: Tüm HTML/CSS arayüz tasarımlarının ve formların bulunduğu kısımdır.

## Lisans
Bu proje eğitim ve kişisel kullanım amaçlıdır.
