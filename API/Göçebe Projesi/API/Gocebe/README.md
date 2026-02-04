# Gocebe Ucak Rezervasyon Sistemi API

Modern, Clean Architecture prensipleriyle gelistirilmis ucak rezervasyon sistemi API'si.

## 📋 Icindekiler

- [Ozellikler](#-ozellikler)
- [Gereksinimler](#-gereksinimler)
- [Kurulum](#-kurulum)
- [Yapilandirma](#-yapilandirma)
- [Kullanim](#-kullanim)
- [API Endpoints](#-api-endpoints)
- [Proje Yapisi](#-proje-yapisi)
- [Guvenlik](#-guvenlik)
- [Test](#-test)

## 🚀 Ozellikler

- **Clean Architecture**: Domain, Application, Persistence ve API katmanlari ayrilmis mimari
- **JWT Authentication**: Token tabanli kimlik dogrulama ve refresh token destegi
- **Role-Based Authorization**: Admin ve User rolleri ile yetkilendirme (BaseController ile standardize)
- **Email Verification**: E-posta dogrulama sistemi
- **Password Reset**: Sifre sifirlama akisi
- **External API Integration**: Dis ucus API'lerinden veri senkronizasyonu
- **Background Services**: Periyodik gorevler (token cleanup, flight sync)
- **Rate Limiting**: Auth endpoint'lerinde rate limiting korumasi
- **AutoMapper**: Otomatik DTO mapping
- **FluentValidation**: Request validation
- **Swagger/OpenAPI**: API dokumantasyonu
- **Health Checks**: Uygulama saglik kontrolu endpoint'leri
- **Performance Optimizations**: N+1 query problemlerinin cozumu, navigation property includes
- **Caching**: Memory cache ile performans iyilestirmeleri (Flight ve Airport servisleri)
- **Code Quality**: Null safety, error handling standardization, code duplication reduction

## 📋 Gereksinimler

- .NET 9.0 SDK
- SQL Server (LocalDB veya SQL Server)
- Visual Studio 2022 veya VS Code

## 🔧 Kurulum

### 1. Repository'yi Klonlayin

```bash
git clone <repository-url>
cd Gocebe
```

### 2. Connection String'i Ayarlayin

`Gocebe.Api/appsettings.json` dosyasinda `ConnectionStrings:DefaultConnection` degerini guncelleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GocebeDb;Trusted_Connection=true;TrustServerCertificate=true"
  }
}
```

### 3. JWT Secret'i Ayarlayin

`Gocebe.Api/appsettings.Development.json` dosyasinda `JWT:Secret` degerini guclu bir secret ile degistirin (en az 32 karakter):

```json
{
  "JWT": {
    "Secret": "YourSuperSecretKeyAtLeast32CharactersLongForDevelopment123!"
  }
}
```

### 4. Email Ayarlarini Yapilandirin (Opsiyonel)

`Gocebe.Api/appsettings.json` dosyasinda `Email` bolumunu doldurun:

```json
{
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "noreply@gocebe.com",
    "SenderName": "Gocebe",
    "Username": "your-email@gmail.com",
    "Password": "your-app-password"
  }
}
```

### 5. Database Migration'lari Calistirin

```bash
cd Gocebe.Api
dotnet ef database update
```

Veya uygulama ilk calistirildiginda otomatik olarak migration'lar uygulanir.

### 6. Uygulamayi Calistirin

```bash
dotnet run --project Gocebe.Api
```

### 7. Swagger UI'ya Erisin

- **HTTPS**: `https://localhost:7283/swagger`
- **HTTP**: `http://localhost:5273/swagger`

## 🔐 Varsayilan Admin Kullanicisi

Development ortaminda otomatik olarak olusturulur:
- **Email**: `admin@gocebe.com`
- **Username**: `admin`
- **Password**: `Admin123!ChangeMe`

⚠️ **ONEMLI**: Production ortaminda mutlaka bu bilgileri degistirin!

## 📚 API Endpoints

### Authentication (Kimlik Dogrulama)

- `POST /api/auth/signup` - Yeni kullanici kaydi
- `POST /api/auth/login` - Kullanici girisi
- `POST /api/auth/refresh` - Token yenileme
- `POST /api/auth/logout` - Cikis
- `POST /api/auth/forgot-password` - Sifre sifirlama talebi
- `POST /api/auth/reset-password` - Sifre sifirlama
- `POST /api/auth/send-verification-email` - E-posta dogrulama gonderme
- `POST /api/auth/verify-email` - E-posta dogrulama

### Account Management (Hesap Yonetimi)

- `GET /api/account/profile` - Profil bilgileri
- `PUT /api/account/profile` - Profil guncelleme
- `POST /api/account/change-password` - Sifre degistirme
- `GET /api/account/reservations` - Kullanicinin rezervasyonlari (pagination destekli)
- `GET /api/account/reservations/{id}` - Rezervasyon detayi

### Flights (Ucuslar)

- `GET /api/Flights` - Tum ucuslari listele (pagination destekli)
- `GET /api/Flights/{id}` - Ucus detayi
- `GET /api/Flights/departure/{airportId}` - Kalkis havalimanina gore ucuslar
- `GET /api/Flights/arrival/{airportId}` - Varis havalimanina gore ucuslar
- `GET /api/Flights/search-external` - Dis API'den ucus ara (`from`, `to`, `date`, `limit`). **Sadece sistemde kayitli IATA kodlari** (veya ad/sehir) kabul edilir; kayitsiz kodlar 400 doner. Giris gerekmez; rate limit: 10/dk.
- `POST /api/Flights` - Yeni ucus olustur (Authorize gerekli)

### Reservations (Rezervasyonlar)

- `GET /api/reservations` - Tum rezervasyonlar
- `GET /api/reservations/{id}` - Rezervasyon detayi
- `GET /api/reservations/pnr/{pnr}` - PNR'ye gore rezervasyon
- `GET /api/reservations/user/{userId}` - Kullaniciya gore rezervasyonlar (pagination destekli)
- `POST /api/reservations` - Yeni rezervasyon olustur

### Admin Endpoints

Tum admin endpoint'leri `/api/admin/*` altinda ve `Admin` rolu gerektirir:

- **Users Management**: `/api/admin/users`
- **Roles Management**: `/api/admin/roles`
- **Reservations Management**: `/api/admin/reservations`
- **Flights Management**: `/api/admin/flights`
- **Statistics**: `/api/admin/statistics`
- **Flight Sync**: `/api/admin/flights/sync`

## 📁 Proje Yapisi

```
Gocebe/
├── Gocebe.Api/              # Presentation Layer (Controllers, Middleware)
│   ├── Controllers/         # API endpoint'leri
│   ├── Models/              # Request/Response modelleri
│   ├── Services/            # API seviyesi servisler
│   └── Authorization/       # Yetkilendirme policy'leri
├── Gocebe.Application/      # Application Layer (Services, DTOs, Contracts)
│   ├── Contracts/           # Service interface'leri
│   ├── Services/            # Is mantigi servisleri
│   ├── Dtos/                # Data Transfer Objects
│   └── Validators/          # FluentValidation validator'lari
├── Gocebe.Domain/           # Domain Layer (Entities, Events, Enums)
│   ├── Entities/            # Domain entity'leri
│   ├── Events/              # Domain event'leri
│   └── Enums/               # Enum'lar
└── Gocebe.Persistence/      # Infrastructure Layer (Repositories, DbContext)
    ├── Data/                # DbContext
    ├── Repositories/        # Repository implementasyonlari
    └── External/            # Dis servis implementasyonlari
```

## 🔒 Guvenlik

- **JWT Token**: Token tabanli kimlik dogrulama
- **Role-Based Authorization**: Rol bazli yetkilendirme (BaseController ile standardize edilmis)
- **Rate Limiting**: Auth endpoint'lerinde rate limiting (dakikada 20 istek)
- **Password Hashing**: ASP.NET Core Identity ile sifre hashleme
- **HTTPS**: Production'da HTTPS zorunlulugu
- **CORS**: Cross-Origin Resource Sharing yapilandirmasi
- **Security Headers**: X-Content-Type-Options, X-Frame-Options, X-XSS-Protection, Referrer-Policy, HSTS
- **Input Validation**: FluentValidation ile kapsamli input dogrulama
- **Null Safety**: Tum null kontrolleri ve guvenli erisim pattern'leri

## 🧪 Test

Postman collection ve environment dosyalari proje kok dizininde:
- `Gocebe.postman_collection.json` - Tum API endpoint'leri icin hazir request'ler
- `Gocebe.postman_environment.json` - Environment degiskenleri

Postman'de import ederek API'yi test edebilirsiniz.

### Health Check Endpoints

- `GET /health` - Genel saglik kontrolu
- `GET /health/ready` - Uygulama hazir mi kontrolu
- `GET /health/live` - Uygulama canli mi kontrolu

## 📝 Notlar

- Development ortaminda Swagger aktif
- Production ortaminda Swagger devre disi
- Email servisi yapilandirilmadiysa email gonderimi basarisiz olur
- External Flight API yapilandirilmadiysa flight sync calismaz
- Tum API endpoint'leri (auth haric) JWT token gerektirir

## 🤝 Katkida Bulunma

1. Fork edin
2. Feature branch olusturun (`git checkout -b feature/amazing-feature`)
3. Commit edin (`git commit -m 'Add amazing feature'`)
4. Push edin (`git push origin feature/amazing-feature`)
5. Pull Request acin

## 📄 Lisans

Bu proje ozel bir projedir.

