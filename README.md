RealEstate.Api

 Türkçe | English

🇹🇷 Proje Açıklaması

RealEstate.Api, emlak ilanlarının (kiralık / satılık) yönetimi için geliştirilmiş
.NET tabanlı bir backend API projesidir.
Proje, gerçek hayattaki bir emlak sisteminin backend tarafını modellemeyi amaçlar.

🇬🇧 Project Description

RealEstate.Api is a .NET-based backend API developed for managing real estate listings
(for rent / for sale).
The project aims to simulate the backend logic of a real-world real estate system.

 Amaç | Purpose
🇹🇷

Bu projenin amacı:

RESTful API geliştirme pratiği yapmak

Katmanlı mimari kullanarak temiz kod yazmak

CRUD işlemleri ve iş mantığını uygulamak

Backend geliştirme sürecini uçtan uca deneyimlemektir

🇬🇧

The purpose of this project is to:

Practice RESTful API development

Apply layered architecture principles

Implement CRUD operations and business logic

Gain end-to-end backend development experience

 Mimari | Architecture
🇹🇷

Proje katmanlı mimari (Layered Architecture) yapısına sahiptir:

API / Controller Katmanı

Business (İş Mantığı) Katmanı

Data Access Katmanı

Model / Entity Katmanı

Bu yapı sayesinde kod:

Daha okunabilir

Daha sürdürülebilir

Genişletilmeye açık hale getirilmiştir

🇬🇧

The project follows a Layered Architecture structure:

API / Controller Layer

Business Logic Layer

Data Access Layer

Model / Entity Layer

This structure improves:

Code readability

Maintainability

Scalability

 Özellikler | Features
🇹🇷

İlan ekleme, güncelleme ve silme (CRUD)

Kiralık ve satılık ilan yönetimi

RESTful endpoint tasarımı

HTTP status code’lara uygun response yapısı

🇬🇧

Create, update, delete listings (CRUD)

Manage rental and sale listings

RESTful endpoint design

Proper HTTP status code responses

🛠 Kullanılan Teknolojiler | Technologies

C#

.NET

ASP.NET Web API

Entity Framework (kullanıyorsan)

SQL Server (kullanıyorsan)

Projeyi Çalıştırma | Running the Project
🇹🇷

Depoyu klonlayın:

git clone https://github.com/gurkanusta/RealEstate.Api.git


Proje dizinine girin:

cd RealEstate.Api


Uygulamayı çalıştırın:

dotnet run


API varsayılan olarak şu adreste çalışır:

https://localhost:5001

🇬🇧

Clone the repository:

git clone https://github.com/gurkanusta/RealEstate.Api.git


Navigate to the project directory:

cd RealEstate.Api


Run the application:

dotnet run


The API will run at:

https://localhost:5001

 Kazanımlar | What I Learned
🇹🇷

REST API tasarımı

Katmanlı mimari kullanımı

Backend iş akışı ve veri yönetimi

Gerçek hayata yakın bir domain üzerinde çalışma

🇬🇧

REST API design

Layered architecture implementation

Backend workflow and data management

Working on a real-world inspired domain

 Gelecek Geliştirmeler | Future Improvements

Kimlik doğrulama (JWT)

Rol bazlı yetkilendirme

Swagger dokümantasyonunun genişletilmesi

Frontend entegrasyonu
