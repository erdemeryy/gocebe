# Gocebe API – Deployment Checklist

Production ortamina gecmeden once asagidaki adimlarin tamamlandigindan emin olun.

---

## 0. Gelistirme (Development)

Dis ucus arama (`/api/Flights/search-external`) icin `FlightApi:ApiKey` gereklidir. Yerel ortamda:

```bash
dotnet user-secrets set "FlightApi:ApiKey" "your-aviationstack-api-key"
```

`appsettings.json` icindeki `REPLACE_VIA_ENV_OR_USER_SECRETS` placeholder’i, gelistirme icin User Secrets veya `appsettings.Development.json` ile override edilmelidir.

---

## 1. Gizli degerler (Secrets)

**`appsettings.json` icinde placeholder kalan asagidaki ayarlar, Production’da mutlaka ortam degiskeni veya User Secrets ile set edilmelidir.** `appsettings.json`’da gercek degerler tutulmamalidir.

| Ayar | Ortam degiskeni ornegi | Aciklama |
|------|------------------------|----------|
| JWT:Secret | `JWT__Secret` | En az 32 karakter; JWT imzalama icin. |
| FlightApi:ApiKey | `FlightApi__ApiKey` | Aviationstack anahtari. **Bossa** search-external yalnizca veritabani kullanir; dis API cagrilmaz. |
| Email:SmtpServer | `Email__SmtpServer` | SMTP sunucu (orn. smtp.example.com). |
| Email:SenderEmail | `Email__SenderEmail` | Gonderici e-posta (orn. noreply@gocebe.com). |
| Email:Username | `Email__Username` | SMTP kullanici adi. |
| Email:Password | `Email__Password` | SMTP sifresi / uygulama sifresi. |
| Seed:AdminPassword | `Seed__AdminPassword` | Ilk seed’te Admin sifresi (sadece ilk kurulum). |

**Ornek (Linux/macOS):**
```bash
export JWT__Secret="production-secret-at-least-32-chars"
export FlightApi__ApiKey="your-aviationstack-api-key"
export Email__Username="noreply@gocebe.com"
export Email__Password="your-app-password"
export Seed__AdminPassword="SecureSeedPassword1!"
```

**User Secrets (gelistirme):**
```bash
dotnet user-secrets set "JWT:Secret" "dev-secret-32-chars-minimum"
dotnet user-secrets set "FlightApi:ApiKey" "your-api-key"
```

---

## 2. CORS

`Cors:AllowedOrigins` icine canli frontend adresi eklenmeli. `appsettings.json`’da `http://localhost:3000`, `http://localhost:5173` ve `https://app.gocebe.com` tanimli. Farkli bir production URL kullaniyorsaniz o adresi de ekleyin.

`appsettings.Production.json` (veya ortam degiskeni) ile Production’da sadece izin verilen origin’leri override edebilirsiniz.

---

## 3. FlightApi anahtari ve .gitignore

- **FlightApi:ApiKey** repository’de sabit kalmamali. `appsettings.json`’da placeholder kullanin; gercek deger ortam degiskeni veya User Secrets ile verilsin.
- `appsettings.Production.json` (icinde secret varsa) `.gitignore`’da yer almali; bu projede tanimli.

---

## 4. Veritabani

- `ConnectionStrings:DefaultConnection` Production connection string’i ile guncellenmeli (ortam degiskeni onerilir).
- Migration’larin uygulandigindan emin olun: `dotnet ef database update`.

---

## 5. Genel kontroller

- [ ] JWT:Secret, FlightApi:ApiKey, Email:*, Seed:AdminPassword Production’da placeholder degil.
- [ ] CORS’ta canli frontend origin’i tanimli.
- [ ] `ASPNETCORE_ENVIRONMENT=Production` ayarli.
- [ ] HTTPS zorunlu; reverse proxy/load balancer ayarlari dogru (ForwardedHeaders).
- [ ] Logging ve `detail` alani: Production’da hassas bilgi aciga cikmadigindan emin olun.

---

**Son guncelleme:** 2026-01-25
