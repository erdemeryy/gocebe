# Gelistirici Secret'lari

`appsettings.Development.json` icinde hassas degerler placeholder olarak birakildi. Yerel gelistirme icin asagidakileri **User Secrets** ile ayarlayin.

## API (Gocebe.Api)

Proje dizininde:

```bash
cd Gocebe.Api
dotnet user-secrets set "FlightApi:ApiKey" "YOUR_AVIATIONSTACK_KEY"
dotnet user-secrets set "AeroDataBox:RapidAPIKey" "YOUR_RAPIDAPI_KEY"
dotnet user-secrets set "JWT:Secret" "EN_AZ_32_KARAKTER_UZUNLUGUNDA_BIR_GIZLI_ANAHTAR"
dotnet user-secrets set "Seed:AdminPassword" "Admin123!ChangeMe"
```

Admin kullanici (Seed) icin sifre en az 8 karakter, buyuk/kucuk harf, rakam ve ozel karakter icermelidir.

## UI (GOCEBEUIWEB)

Stripe test key'leri icin User Secrets kullanin veya `appsettings.Development.json` icinde yerel degerlerinizi yazin (bu dosyayi .gitignore'a ekleyebilirsiniz).
