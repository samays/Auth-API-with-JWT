# DotNet Kütüphaneler API

ASP.NET Core 8.0 ile geliştirilmiş kullanıcı kimlik doğrulama API'si.

## Kullanılan Teknolojiler

| Paket | Versiyon | Açıklama |
|-------|----------|----------|
| ASP.NET Core | 8.0 | Web framework |
| Entity Framework Core | 8.0.0 | ORM |
| ASP.NET Core Identity | 8.0.0 | Kullanıcı yönetimi |
| AutoMapper | 12.0.1 | DTO mapping |
| FluentValidation | 11.3.1 | Model doğrulama |
| JWT Bearer | 8.0.0 | Token doğrulama |
| Swashbuckle | 6.6.2 | Swagger / OpenAPI |

## Özellikler

- Kullanıcı kaydı (Register)
- Kullanıcı girişi (Login)
- JWT token üretimi
- FluentValidation ile model doğrulama
- AutoMapper ile DTO mapping
- Swagger UI dokümantasyonu

## Kurulum

1. Repoyu klonla

```bash
git clone https://github.com/kullaniciadi/DotNetKutuphaneler.git
cd DotNetKutuphaneler
```

2. `appsettings.json` içine JWT ayarlarını ekle

```json
{
  "Jwt": {
    "SecretKey": "buraya-gizli-anahtar-yaz",
    "Issuer": "DotNetKutuphaneler",
    "Audience": "DotNetKutuphaneler"
  }
}
```

3. Projeyi çalıştır

```bash
dotnet run
```

4. Swagger UI'a git

```
https://localhost:7142/swagger
```

## API Endpoints

| Method | Endpoint | Açıklama |
|--------|----------|----------|
| POST | /api/Auth/register | Yeni kullanıcı kaydı |
| POST | /api/Auth/login | Kullanıcı girişi + JWT token |

## Register İsteği

```json
{
  "userName": "samay",
  "firstname": "string",
  "lastName": "string",
  "email": "samay@gmail.com",
  "password": "pass123"
}
```

## Login İsteği

```json
{
  "userNameOrEmail": "samay",
  "password": "pass123"
}
```

## Login Yanıtı

```json
{
  "message": "Kullanıcı girişi başarılıdır",
  "jwt": "eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9..."
}
```

## Proje Yapısı

```
DotNetKutuphaneler/
├── Controllers/
│   └── AuthController.cs
├── DTOs/
│   ├── RegisterDto.cs
│   └── LoginRequestDto.cs
├── Models/
│   └── AppUser.cs
├── Validators/
│   ├── RegisterDtoValidator.cs
│   └── LoginRequestDtoValidator.cs
├── MappingProfile/
│   └── MappingProfile.cs
├── Content/
│   └── ApplicationDbContext.cs
├── JwtProvider.cs
└── Program.cs
```

## Notlar

- Veritabanı olarak **InMemory** kullanılmaktadır, uygulama kapandığında veriler silinir.
- Production ortamında SQL Server veya PostgreSQL'e geçilmesi önerilir.
- JWT Secret Key `appsettings.json` içinde saklanmaktadır, production'da environment variable kullanın.
