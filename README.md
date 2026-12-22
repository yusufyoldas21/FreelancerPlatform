# Freelancer İş İlanı Platformu

İşverenlerin proje ilanı açabildiği, freelancer'ların bu ilanlara fiyat teklifi ve mesaj gönderebildiği, kabul edilen teklifin otomatik olarak aktif bir işe dönüşüp diğer tekliflerin sistem tarafından reddedildiği web tabanlı iş eşleştirme platformudur.

## Grup Üyeleri
* **Yusuf Yoldaş** – [230304051]
* **Yusuf Mağaç** – [230304024]

## Kullanılan Teknolojiler
* **Backend:** ASP.NET Core 8.0 (Razor Pages & Web API)
* **Veritabanı:** Microsoft SQL Server
* **ORM:** Entity Framework Core (Code-First)
* **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity
* **Frontend:** HTML5, CSS3, Bootstrap 5, JavaScript

## Veritabanı Mimarisi
Proje ilişkisel veritabanı tasarımına uygun olarak 6 ana tablo (ve Identity tabloları) üzerine kurulmuştur:
* `Isveren` (1:N `Ilan`)
* `Freelancer` (1:N `Teklif`)
* `Ilan` (1:N `Teklif`)
* `Teklif` (1:1 `Is` — Kabul edilen teklif işe dönüşür)
* `Is` (1:N `Degerlendirme`)
* `Degerlendirme` (Karşılıklı puanlama ve yorum)

## Kurulum ve Çalıştırma Adımları
1. Repoyu bilgisayarınıza klonlayın:
   ```bash
   git clone <REPO_LINKINIZ>
   cd FreelancerPlatform