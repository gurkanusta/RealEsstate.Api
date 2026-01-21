 RealEstate.Api

RealEstate.Api, emlak ilanlarının (kiralık / satılık) yönetilmesi için geliştirilmiş
.NET tabanlı bir backend API projesidir. Proje, gerçek hayattaki bir emlak
sisteminin backend işleyişini modellemeyi amaçlamaktadır.

Bu proje, RESTful API geliştirme, katmanlı mimari kullanımı ve backend iş
akışlarını uçtan uca deneyimlemek amacıyla oluşturulmuştur.

---

Proje Amacı

Bu projenin amacı RESTful API geliştirme pratiği yapmak, katmanlı mimari
kullanarak temiz ve sürdürülebilir kod yazmak, CRUD işlemleri ve iş mantığını
uygulamak ve backend geliştirme sürecini uçtan uca deneyimlemektir.

---

🧱 Mimari Yapı

Proje katmanlı mimari (Layered Architecture) prensiplerine uygun olarak
geliştirilmiştir. API / Controller katmanı, Business (iş mantığı) katmanı,
Data Access katmanı ve Model / Entity katmanlarından oluşmaktadır.
Bu yapı sayesinde kod okunabilirliği artırılmış, bakım ve geliştirme
süreçleri kolaylaştırılmıştır.

---

 Özellikler

- İlan ekleme, güncelleme ve silme (CRUD)
- Kiralık ve satılık ilan yönetimi
- RESTful endpoint tasarımı
- HTTP durum kodlarına uygun response yapısı

---

## 🛠 Kullanılan Teknolojiler

- C#
- .NET
- ASP.NET Web API
- Entity Framework
- SQL Server

---

Projeyi Çalıştırma

| Adım | Açıklama | Komut / Bilgi |
|-----:|----------|---------------|
| 1 | Projeyi klonlayın | `git clone https://github.com/gurkanusta/RealEstate.Api.git` |
| 2 | Proje dizinine girin | `cd RealEstate.Api` |
| 3 | Uygulamayı çalıştırın | `dotnet run` |
| 4 | API


Kazanımlar

REST API tasarımı

Katmanlı mimari kullanımı

Backend iş akışı ve veri yönetimi

Gerçek hayata yakın bir domain üzerinde çalışma deneyimi

Gelecek Geliştirmeler

JWT tabanlı kimlik doğrulama

Rol bazlı yetkilendirme

Swagger dokümantasyonunun genişletilmesi

Frontend entegrasyonu
