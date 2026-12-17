# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci Numarası:** B211200015

**Adı Soyadı:** Selim Efiloğlu

**Ders Grubu:** WEB PROGRAMLAMA 1. Öğretim A Grubu

**GitHub:** https://github.com/azcokgeek/veteriner-klinik-sistemi

---

## 1. Proje Hakkında

Veteriner Kliniği Randevu ve Hasta Takip Sistemi, veteriner kliniklerinin hizmetlerini, veteriner hekimlerini, evcil hayvanların sağlık kayıtlarını ve randevularını yönetebilmesini amaçlayan bir web uygulamasıdır.

Sistem; hayvan sahiplerinin hesap oluşturarak evcil hayvanlarını kaydetmesini, hayvan bilgilerini yönetmesini ve veteriner kliniği hizmetlerine erişmesini hedeflemektedir.

Ayrıca REST API ve Model Context Protocol (MCP) entegrasyonlarıyla uygulamanın farklı sistemler ve yapay zekâ asistanları tarafından kullanılabilmesi amaçlanmaktadır.

## 2. Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- SQL Server LocalDB
- ASP.NET Core Identity
- REST API
- Model Context Protocol (MCP)
- HTML5
- CSS3
- JavaScript
- Bootstrap 5

## 3. Sistem Özellikleri

### Kullanıcı ve Yetkilendirme

Sistemde üç kullanıcı rolü bulunmaktadır:

- **Admin:** Sistem genelindeki yönetim işlemlerini gerçekleştirebilir.
- **Veterinarian:** Hayvan kayıtlarını görüntüleyebilir ve veteriner işlemlerini gerçekleştirmek üzere tanımlanmıştır.
- **Member:** Kendi hesabına ait evcil hayvanları yönetebilir.

Kullanıcı kayıt, giriş ve çıkış işlemleri ASP.NET Core Identity ile gerçekleştirilmektedir.

### Evcil Hayvan Yönetimi

Üyeler kendi evcil hayvanlarını sisteme kaydedebilir, görüntüleyebilir, güncelleyebilir ve silebilir.

Yetkilendirme kontrolleri sayesinde üyeler yalnızca kendi hayvanlarına erişebilir. Admin ve veteriner rolleri tüm hayvan kayıtlarını görüntüleyebilir.

## 4. Veritabanı Modeli

Veritabanı SQL Server ve Entity Framework Core Code First yaklaşımıyla oluşturulmuştur.

Temel varlıklar:

- ApplicationUser
- Pet
- Veterinarian
- VeterinaryService
- Appointment
- VaccineRecord

### ER Diyagramı

```mermaid
erDiagram
    ApplicationUser ||--o{ Pet : owns
    ApplicationUser ||--o| Veterinarian : has
    Pet ||--o{ Appointment : has
    Veterinarian ||--o{ Appointment : handles
    VeterinaryService ||--o{ Appointment : includes
    Pet ||--o{ VaccineRecord : receives

    ApplicationUser {
        string Id PK
        string FullName
        string Email
    }

    Pet {
        int Id PK
        string Name
        string Species
        string Breed
        datetime BirthDate
        string Gender
        string OwnerId FK
    }

    Veterinarian {
        int Id PK
        string Specialization
        string Biography
        string UserId FK
    }

    VeterinaryService {
        int Id PK
        string Name
        string Description
        decimal Price
        int DurationMinutes
    }

    Appointment {
        int Id PK
        datetime AppointmentDate
        string Notes
        int PetId FK
        int VeterinarianId FK
        int VeterinaryServiceId FK
    }

    VaccineRecord {
        int Id PK
        string VaccineName
        datetime ApplicationDate
        datetime NextDoseDate
        int PetId FK
    }
```

## 5. REST API

Uygulamada evcil hayvan yönetimi için REST API geliştirilmiştir.

API uç noktası:

`/api/pets`

| HTTP Metodu | Endpoint | Açıklama |
|---|---|---|
| GET | `/api/pets` | Hayvanları listeler |
| GET | `/api/pets/{id}` | Hayvan detayını getirir |
| POST | `/api/pets` | Yeni hayvan oluşturur |
| PUT | `/api/pets/{id}` | Hayvan bilgilerini günceller |
| DELETE | `/api/pets/{id}` | Hayvan kaydını siler |

API işlemlerinde DTO kullanılmıştır.

### Örnek POST isteği

```json
{
  "name": "Misket",
  "species": "Cat",
  "breed": "Tekir",
  "birthDate": "2024-05-10",
  "gender": "Female",
  "notes": "Kontrol kaydı"
}
```

### Kullanılan HTTP durum kodları

- `200 OK`: İstek başarılı.
- `201 Created`: Yeni kayıt oluşturuldu.
- `204 No Content`: Güncelleme veya silme başarılı.
- `400 Bad Request`: Geçersiz istek.
- `401 Unauthorized`: Kimlik doğrulaması gerekli.
- `403 Forbidden`: Erişim yetkisi yok.
- `404 Not Found`: Kayıt bulunamadı.

## 6. MCP Entegrasyonu

Uygulama, Model Context Protocol kullanılarak yapay zekâ asistanlarının uygulama işlevlerine erişebilmesini sağlayacak şekilde geliştirilmiştir.

MCP sunucu adresi:

`/mcp`

Mevcut MCP araçları:

| Araç | Açıklama |
|---|---|
| `get_my_pets` | Giriş yapan kullanıcının evcil hayvanlarını listeler. |
| `get_pet_details` | Belirtilen evcil hayvanın detaylarını getirir. |
| `add_pet` | Giriş yapan üyenin hesabına yeni evcil hayvan kaydeder. |

MCP araçları, MVC ve REST API ile aynı `IPetService` servis katmanını kullanmaktadır.

MCP bağlantısı ve araç testleri MCP Inspector ile gerçekleştirilmiştir.

Yetkilendirme kontrolleri sayesinde kullanıcılar yalnızca erişim izinleri bulunan hayvan kayıtları üzerinde işlem yapabilir.

## 7. Ortak Servis Katmanı

Uygulamada iş kurallarının farklı katmanlarda tekrar edilmesini önlemek amacıyla servis katmanı oluşturulmuştur.

Mevcut evcil hayvan yönetimi servisleri:

- `IPetService`
- `PetService`

MVC Controller, REST API Controller ve MCP araçları bu servis üzerinden veritabanı işlemlerini gerçekleştirir.

## 8. Proje Kurulumu

Projeyi yerel bilgisayarda çalıştırmak için:

1. GitHub deposunu klonlayın.
2. .NET 10 SDK'nın kurulu olduğundan emin olun.
3. `appsettings.json` içerisindeki veritabanı bağlantı dizesini kendi ortamınıza göre düzenleyin.
4. Terminalde proje dizinine geçin.
5. Migration'ları uygulayın.
6. Uygulamayı başlatın.

Komutlar:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

## 9. Geliştirme Durumu

Proje geliştirme süreci devam etmektedir. Yeni modüller ve sistem özellikleri tamamlandıkça bu doküman güncellenecektir.
