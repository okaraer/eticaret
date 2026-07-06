# E-Ticaret Projesi

Bu repo, Angular tabanlı istemci (client), .NET tabanlı API (backend) ve PostgreSQL veritabanından oluşan örnek bir e-ticaret uygulamasıdır.

## İçerik

- Client: Angular (ürün listeleme, detay, sepet, sipariş ekranları)
- API: .NET 9 Web API (kimlik doğrulama, ürün/sipariş yönetimi)
- Veritabanı: PostgreSQL

## Lokal Çalıştırma

### 1) PostgreSQL

Makinenizde PostgreSQL çalışıyor olmalı.
- Uygulama varsayılan olarak ilk çalışırken db ve örnek verileri oluşturur. Örnek veriler [api/src/Infrastructure/Persistence/SeedData.cs](api/src/Infrastructure/Persistence/SeedData.cs) içinde yer almaktadır.
- Host: localhost
- Port: 5432
- Database: ecommerce_db_dev
- Username: postgres
- Password: postgres

Gerekirse bağlantı bilgisini [api/src/Presentation/ECommerce.API/appsettings.Development.json](api/src/Presentation/ECommerce.API/appsettings.Development.json) içinde güncelleyebilirsiniz.

### 2) API

```bash
cd api/src/Presentation/ECommerce.API
dotnet restore
dotnet run
```

API varsayılan olarak şu adreste açılır:

- http://localhost:5055

### 3) Client

```bash
cd client/ecommerce-client
npm install
npm start
```

Client şu adreste açılır:

- http://localhost:4200

## Basit Kullanım Senaryosu

Aşağıdaki akış, uygulamanın temel kullanımını hızlıca görmenizi sağlar:

1. Uygulamayı açın: http://localhost:4200
2. Kayıt ol ekranından yeni kullanıcı oluşturun.
3. Giriş yapın.
4. Ürünler ekranına gidin ve bir ürün detayını açın.
5. Adet seçip ürünü sepete ekleyin.
6. Menüde Sepetim alanındaki sayı rozeti ile sepet adedinin güncellendiğini kontrol edin.
7. Sepet ekranında ürün adetini artırıp azaltın.
8. Siparişi tamamlayın.
9. Siparişlerim ekranında oluşturduğunuz siparişi görüntüleyin.

Admin rolü ile test etmek isterseniz:

1. Admin hesabı ile giriş yapın. (admin@eticaret.com / Admin123!)
2. Stok Yönetimi ekranında ürünleri listeleyin/silin.
3. Sipariş Yönetimi ekranında sipariş durumlarını güncelleyin.

## Proje Yapısı

```text
eticaret/
├─ api/
│  ├─ src/
│  │  ├─ Core/
│  │  ├─ Infrastructure/
│  │  └─ Presentation/
│  └─ tests/
├─ client/
│  └─ ecommerce-client/
├─ db/
└─ README.md
```

## Basit Mimari

Bu proje Onion Architecture (Soğan Mimarisi) yaklaşımıyla kurgulanmıştır.
Uygulama katmanları özetle şu şekilde çalışır:

1. Angular client, API'ye HTTP istekleri gönderir.
2. API katmanı isteği ilgili uygulama servislerine/handler'lara yönlendirir.
3. Infrastructure katmanı veritabanı işlemlerini gerçekleştirir.
4. PostgreSQL veriyi saklar ve sorgular.

Özet akış:

```text
Angular Client -> .NET API -> Application/Core -> Infrastructure (EF Core) -> PostgreSQL
```

## Kullanılan Paketler

### Client (Angular)

- @angular/common
- @angular/core
- @angular/forms
- @angular/router
- bootstrap
- rxjs
- sweetalert2
- zone.js

### API (.NET)

- Microsoft.EntityFrameworkCore
- Npgsql.EntityFrameworkCore.PostgreSQL
- Microsoft.AspNetCore.Authentication.JwtBearer
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- MediatR
- FluentValidation.DependencyInjectionExtensions
- AutoMapper
- Serilog.AspNetCore
- Swashbuckle.AspNetCore


## Notlar

- API ve client'ı ayrı terminallerde çalıştırmanız gerekir.
- Client'ın API adresi `src/environments/environment.ts` dosyasından yönetilir.