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

 ## Proje ve Ekip Bilgileri
Ders: Web Programlama ve Veritabanı Sistemleri

Teknoloji Yığını: ASP.NET Core 8.0 (Razor Pages & Web API), C#, Microsoft SQL Server, Entity Framework Core (Code-First), ASP.NET Core Identity, Bootstrap 5

##  Sistem Özeti ve Temel İş Kuralları
Platform; işverenlerin bütçe, teslim süresi ve gerekli beceri bilgilerini girerek proje ilanı açabildiği, freelancer'ların ise açık ilanlara fiyat teklifi ve açıklama mesajı göndererek başvurabildiği web tabanlı bir iş eşleştirme uygulamasıdır. Bir ilana birden fazla teklif gelebilir ancak işveren bunlardan yalnızca birini kabul edebilir; kabul edilen teklif otomatik olarak aktif bir İş kaydına dönüşürken aynı ilana ait diğer tüm teklifler sistem tarafından otomatik olarak Reddedildi durumuna çekilir. İş tamamlandığında taraflar birbirine 1–5 aralığında puan verip yorum yazabilir ve freelancer profilinde geçmiş işler ile ortalama puan görüntülenir.
## Uygulanan Güvenlik Önlemleri
-Şifre Hashleme: Kullanıcı parolaları veritabanında açık metin olarak tutulmaz; ASP.NET Core Identity PasswordHasher altyapısı ile PBKDF2 algoritması ve rastgele üretilen salt değerleri kullanılarak tek yönlü hashlenir.
-Oturum (Session/Cookie) Yönetimi ve Yetkilendirme: Kimlik doğrulama çerezleri HttpOnly ve SameSite bayraklarıyla korunmaktadır. Sayfa ve işlem bazlı erişimler [Authorize] nitelikleri ve rol bazlı kontroller (Isveren ve Freelancer rolleri) ile sınırlandırılmıştır.
-SQL Injection Koruması: Tüm veritabanı işlemleri Entity Framework Core LINQ sorguları üzerinden parametreli olarak çalıştırılmakta, doğrudan SQL metin birleştirmesi kullanılmamaktadır.
-CSRF ve XSS Önlemleri: Razor Pages formlarında yerleşik Anti-Forgery Token doğrulaması aktiftir. Kullanıcı girdileri Razor görünüm motoru tarafından otomatik olarak HTML encode edilerek XSS saldırılarına karşı korunmaktadır.
-REST API Endpoint'leri
GET /api/ilanlar: Sistemdeki aktif iş ilanlarını JSON formatında listeler.

GET /api/ilanlar/{id}: Belirtilen kimliğe sahip ilanın detaylarını ve teklif sayısını döndürür.

POST /api/teklifler: İlgili ilana yeni fiyat teklifi kaydı oluşturur.

## Bilinen Hatalar ve Mevcut Kısıtlar
Teklif onaylandığında veya iş durumu değiştiğinde harici bir e-posta bildirim servisi çalışmamakta, durum güncellemeleri kullanıcı panelleri üzerinden takip edilmektedir.

Freelancer profillerine portfolyo dosyası veya görsel yükleme modülü mevcut sürümde yer almamaktadır.

Uygulama şu aşamada yerel SQL Server ortamında çalışacak şekilde yapılandırılmıştır; canlı sunucu yayını henüz yapılmamıştır.
