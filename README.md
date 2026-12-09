# 🏨 ApiConsumeHotelProject | Otel Rezervasyon ve Yönetim Sistemi

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API%20%26%20MVC-0078D4?style=for-the-badge)
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge)
![Identity](https://img.shields.io/badge/ASP.NET%20Core-Identity-6C3483?style=for-the-badge)

## 📌 Proje Hakkında

Bu projeyi, Murat Yücedağ’ın Udemy’deki **ASP.NET Core API, Rapid API ve API Consume** eğitimi kapsamında, otel rezervasyon sitesi örneğini adım adım uygulayarak geliştirdim.

ApiConsumeHotelProject, ziyaretçilerin otel odalarını ve hizmetlerini inceleyebildiği, rezervasyon talebi gönderebildiği ve iletişim formunu kullanabildiği bir web uygulamasıdır. Yönetim paneli, otelin rezervasyon, oda, misafir, personel ve içerik kayıtlarını bir araya getirir.

Projede web arayüzünü ve API’yi ayrı uygulamalar olarak geliştirdim. Web arayüzü otel verilerini HTTP istekleriyle API’den alır. API, ilgili işlemleri iş mantığı ve veri erişim katmanları üzerinden yürütür.

## ✨ Proje Özellikleri

| Modül | Açıklama |
| --- | --- |
| 🛏️ Oda Yönetimi | Otel odalarının web sitesinde listelenmesi ve oda kayıtlarının yönetilmesi |
| 📅 Rezervasyon | Ziyaretçilerden rezervasyon talebi alınması ve kayıtların yönetim panelinden takibi |
| 👥 Misafir ve Personel | Misafir ve personel kayıtlarının yönetilmesi |
| 🛎️ Otel Hizmetleri | Otelin sunduğu hizmetlerin ziyaretçi sayfalarında yayımlanması |
| 💬 İletişim | İletişim formundan mesaj alınması ve mesaj kategorilerinin yönetilmesi |
| ⭐ Site İçeriği | Hakkımızda ve müşteri görüşleri bölümlerinin yönetilmesi |
| 📊 Yönetim Paneli | Otel kayıtlarıyla ilgili özet verilerin görüntülenmesi |
| 🔐 Kullanıcı Hesapları | ASP.NET Core Identity ile kullanıcı ve oturum işlemleri |

## 🧱 Katmanlı Mimari

| Proje | Sorumluluğu |
| --- | --- |
| `EntityLayer` | Oda, rezervasyon, misafir ve personel gibi uygulama varlıkları |
| `DataAccessLayer` | Entity Framework Core ile veritabanı erişimi |
| `BusinessLayer` | Uygulama kuralları ve servisler |
| `DtoLayer` | Katmanlar arasında aktarılan verilerin modelleri |
| `WebApi` | Otel verilerini ve işlemlerini HTTP uç noktaları üzerinden sunan ASP.NET Core API |
| `WebUI` | Ziyaretçi sayfaları, rezervasyon formu ve `Areas/Admin` altındaki yönetim paneli |

### 🔄 Rezervasyon akışı

1. Ziyaretçi web arayüzündeki rezervasyon formunu doldurur.
2. `WebUI`, rezervasyon bilgilerini HTTP isteğiyle `WebApi` projesine gönderir.
3. API, talebi iş mantığı ve veri erişim katmanları üzerinden işler.
4. Kaydedilen rezervasyon, yönetim panelinde takip edilir.

## 🛠️ Kullanılan Teknolojiler

- **C# ve .NET 8** ile uygulama geliştirme
- **ASP.NET Core Web API** ile REST uç noktaları
- **ASP.NET Core MVC ve Razor** ile ziyaretçi ve yönetim ekranları
- **Entity Framework Core ve SQL Server** ile veritabanı işlemleri
- **ASP.NET Core Identity** ile kullanıcı ve oturum yönetimi
- **AutoMapper** ile modeller arasında veri eşleştirme
- **FluentValidation** ile form verilerinin doğrulanması

## 🚀 Yerelde Çalıştırma

1. Repoyu klonlayın.

   ```bash
   git clone https://github.com/ynclksami/ApiConsumeHotelProject.git
   ```

2. `ApiConsumeHotelProject.sln` dosyasını .NET 8 SDK’nın kurulu olduğu ortamda Visual Studio ile açın ve NuGet paketlerini geri yükleyin.
3. SQL Server bağlantı ayarlarını yerel veritabanınıza göre düzenleyin ve projenin veritabanı şemasını hazırlayın.
4. `WebApi` projesini başlatın.
5. `WebUI` projesindeki API isteklerinin `WebApi` uygulamasının çalıştığı adrese yönlendiğini kontrol edin ve `WebUI` projesini başlatın.

## 📝 Geliştirme Notları

- E-posta gönderme işlevinin tamamlanması
- E-posta aboneliği formundaki doğrulama hatasının giderilmesi
