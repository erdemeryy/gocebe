# Gocebe API – Frontend Sozlesmesi

Frontend entegrasyonu icin yanit formatlari, hata kodlari ve kritik endpoint’ler.

---

## 1. Kimlik dogrulama (Auth)

### Basarili yanit (Login, Signup, Refresh)

HTTP 200, body `TokenModel`:

```json
{
  "accessToken": "eyJ...",
  "expiresAtUtc": "2026-01-25T14:00:00Z",
  "refreshToken": "...",
  "refreshTokenExpiresAtUtc": "2026-02-08T12:00:00Z",
  "userId": "guid",
  "userName": "kullanici",
  "roles": ["User"]
}
```

### Auth hatalari

- **401 Unauthorized:** `{ "message": "Invalid credentials" }` veya benzeri.
- **400 BadRequest:** `{ "errors": ["..."] }` (Signup validasyon) veya `{ "success": false, "message": "..." }`.

---

## 2. Veri endpoint’leri

### Basari

HTTP 200, `SuccessDataResult<T>`:

```json
{
  "data": { ... },
  "success": true,
  "message": "..."
}
```

`data` tek nesne veya dizi olabilir. `message` bos olabilir.

### Veri hatalari

- **400 BadRequest:** `{ "success": false, "message": "..." }`
- **403 Forbidden:** Sahiplik/izin yok (orn. baska kullanicinin rezervasyonuna erisim).
- **404 NotFound:** Ayni `{ "success": false, "message": "..." }` (bazen `data: null`).

---

## 3. Sunucu ve ag hatalari

`Content-Type: application/problem+json`:

```json
{
  "title": "Gecersiz Istek",
  "status": 400,
  "detail": "...",
  "errors": { "AlanAdi": ["hata1", "hata2"] },
  "traceId": "..."
}
```

- **429 Too Many Requests:** Rate limit (auth, search-external).
- **502 Bad Gateway:** Dis API (orn. Aviationstack) erisilemedi.
- **504 Gateway Timeout:** Zaman asimi.
- **500 Internal Server Error:** Beklenmeyen hata. `detail` sadece Development’ta dolu olabilir.

---

## 4. Sayfalama

**Istek:** `PagedRequest` (query)

- `pageNumber`: varsayilan 1
- `pageSize`: varsayilan 10, ust sinir 100

**Yanit:** `PagedResult<T>`

- `items`, `totalCount`, `pageNumber`, `pageSize`
- `totalPages`, `hasPreviousPage`, `hasNextPage`

---

## 5. Onemli endpoint’ler (ozet)

| Amac | Method | Endpoint | Not |
|------|--------|----------|-----|
| Havalimani arama | GET | `/api/airports/search?query=&limit=20` | Giris gerekmez (`AllowAnonymous`) |
| Dis ucus arama | GET | `/api/Flights/search-external?from=&to=&date=&limit=20` | Giris gerekmez; rate limit 10/dk |
| Dis ucusu ice aktar | POST | `/api/Flights/import-from-external` (body: `ExternalFlightDto`) | `[Authorize]` gerekir |
| Rezervasyon olustur | POST | `/api/Reservations` (`Tickets[].reservationId` ve `Payment.reservationId` opsiyonel; yeni rezervasyonda backend `reservation.Id` kullanir) | `[Authorize]` gerekir |
| Rezervasyonlarim | GET | `/api/Reservations` veya `/api/account/reservations` | Sahiplik: User kendi, Admin tumu |
| Rezervasyon iptal | POST | `/api/Reservations/{id}/cancel` | Sadece kendi rezervasyonunuz veya Admin |

---

## 6. CORS

Izin verilen origin’ler `Cors:AllowedOrigins` ile yapilandirilir. Development’ta bos dizi ise tum origin’lere izin verilir. Production’da `http://localhost:3000`, `http://localhost:5173` ve canli frontend URL’i eklenmeli.

---

## 7. Kullanilan HTTP durum kodlari

400, 401, 403, 404, 429, 502, 504, 500.

---

**Son guncelleme:** 2026-01-25
