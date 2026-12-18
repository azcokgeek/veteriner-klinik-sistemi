# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci Numarası:** B211200015
**Adı Soyadı:** Selim Efiloğlu
**Ders Grubu:** WEB PROGRAMLAMA 1. Öğretim A Grubu
**GitHub Deposu:** https://github.com/azcokgeek/veteriner-klinik-sistemi

---

## 1. Proje Hakkında

Veteriner Kliniği Randevu ve Hasta Takip Sistemi, veteriner kliniklerinin günlük işlemlerini dijital ortamda yönetebilmesi amacıyla geliştirilmiş bir web uygulamasıdır.

Sistem üzerinden evcil hayvan sahipleri hayvanlarını kaydedebilir, veterinerlik hizmetlerini inceleyebilir, randevu oluşturabilir ve hayvanlarının aşı kayıtlarını takip edebilir. Veteriner hekimler kendilerine ait randevuları görüntüleyebilir, randevuları onaylayabilir veya reddedebilir ve muayene notlarını kaydedebilir. Yöneticiler ise sistemdeki temel kayıtları ve veteriner çalışma saatlerini yönetebilir.

Proje, ASP.NET Core MVC mimarisi kullanılarak geliştirilmiştir. Veritabanı işlemlerinde Entity Framework Core, kullanıcı yönetimi ve yetkilendirmede ASP.NET Core Identity kullanılmıştır. Ayrıca REST API ve Model Context Protocol (MCP) entegrasyonları eklenmiştir.

## 2. Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama programlama dili |
| .NET 10 | Uygulama platformu |
| ASP.NET Core MVC | Web uygulaması mimarisi |
| Entity Framework Core | ORM ve veritabanı işlemleri |
| SQL Server | İlişkisel veritabanı |
| ASP.NET Core Identity | Kullanıcı, giriş ve rol yönetimi |
| REST API | Uygulama verilerine HTTP üzerinden erişim |
| Model Context Protocol | Yapay zekâ istemcileriyle entegrasyon |
| Bootstrap 5 | Arayüz tasarımı |
| HTML, CSS, JavaScript | Ön yüz geliştirme |

## 3. Sistem Özellikleri

### 3.1. Kullanıcı ve Rol Yönetimi

Sistemde üç farklı kullanıcı rolü bulunmaktadır:

- **Admin:** Veteriner hekimleri, veterinerlik hizmetlerini ve sistem kayıtlarını yönetir. Veterinerlerin haftalık çalışma saatlerini belirleyebilir.
- **Veterinarian:** Kendisine atanmış randevuları görüntüler, randevuları onaylar veya reddeder ve muayene notu girerek randevuyu tamamlar.
- **Member:** Sisteme kayıt olabilir, evcil hayvanlarını ekleyebilir, kendi hayvanlarına ait sağlık kayıtlarını görüntüleyebilir ve randevu talebi oluşturabilir.

ASP.NET Core Identity kullanılarak kimlik doğrulama ve rol bazlı yetkilendirme sağlanmıştır. Kullanıcıların yalnızca yetkili oldukları verilere erişebilmesi için sahiplik kontrolleri uygulanmıştır.

### 3.2. Evcil Hayvan Yönetimi

Üyeler kendilerine ait evcil hayvanların kayıtlarını oluşturabilir, görüntüleyebilir, düzenleyebilir ve silebilir.

Hayvan kayıtlarında isim, tür, ırk, doğum tarihi, cinsiyet ve açıklama bilgileri tutulmaktadır.

### 3.3. Veteriner ve Hizmet Yönetimi

Yöneticiler veteriner hekim kayıtlarını oluşturabilir ve düzenleyebilir. Veterinerin adı, e-posta adresi, uzmanlık alanı ve biyografi bilgileri tutulur.

Veterinerlik hizmetleri; hizmet adı, açıklama, ücret ve tahmini işlem süresi bilgileriyle yönetilir.

### 3.4. Veteriner Çalışma Saatleri

Yöneticiler her veteriner için haftanın günlerine göre çalışma saatleri belirleyebilir.

Randevu oluşturulurken seçilen günün çalışma saati kontrol edilir. Randevunun hizmet süresi de hesaba katılır. Çalışma saatleri dışında kalan veya başka bir randevuyla çakışan talepler kabul edilmez.

### 3.5. Randevu Yönetimi

Üyeler kendi evcil hayvanları için veteriner ve hizmet seçerek randevu talebi oluşturabilir.

Randevular başlangıçta **Pending (Bekliyor)** durumunda oluşturulur. Admin veya ilgili veteriner randevuyu onaylayabilir ya da reddedebilir.

Randevu uygunluğu kontrol edilirken:
- Veterinerin çalışma saatleri,
- Hizmetin süresi,
- Aynı veterinerin mevcut randevuları,
- Randevunun geçmiş bir tarihte olup olmadığı

dikkate alınır.

Veteriner, onaylanmış randevulara muayene notu ekleyerek randevuyu **Completed (Tamamlandı)** durumuna getirebilir.

### 3.6. Aşı Kayıtları

Evcil hayvanlara ait aşı kayıtları sistemde tutulur. Aşı adı, uygulama tarihi, sonraki doz tarihi ve açıklama bilgileri kaydedilebilir.

Bu kayıtlar sayesinde hayvanların geçmiş aşı işlemleri ve yaklaşan doz tarihleri takip edilebilir.

## 4. Veritabanı Tasarımı

Veritabanı, Entity Framework Core Code First yaklaşımıyla oluşturulmuş ve migration kullanılarak yönetilmiştir.

Temel tablolar ve ilişkileri aşağıdaki ER diyagramında gösterilmiştir.

```mermaid
erDiagram
    ApplicationUser ||--o{ Pet : owns
    ApplicationUser ||--o| Veterinarian : has
    Pet ||--o{ VaccineRecord : has
    Pet ||--o{ Appointment : has
    Veterinarian ||--o{ Appointment : receives
    Veterinarian ||--o{ VeterinarianWorkingHour : has
    VeterinaryService ||--o{ Appointment : includes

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

    VeterinarianWorkingHour {
        int Id PK
        int DayOfWeek
        time StartTime
        time EndTime
        int VeterinarianId FK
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
        string ExaminationNotes
        int Status
        int PetId FK
        int VeterinarianId FK
        int VeterinaryServiceId FK
    }

    VaccineRecord {
        int Id PK
        string VaccineName
        datetime ApplicationDate
        datetime NextDoseDate
        string Notes
        int PetId FK
    }
```

### Temel İlişkiler

- Bir kullanıcı birden fazla evcil hayvana sahip olabilir.
- Bir kullanıcı veteriner hesabıyla ilişkilendirilebilir.
- Bir evcil hayvanın birden fazla aşı kaydı bulunabilir.
- Bir evcil hayvanın birden fazla randevusu olabilir.
- Bir veterinerin birden fazla randevusu ve çalışma saati kaydı olabilir.
- Bir veterinerlik hizmeti birden fazla randevuda kullanılabilir.

Kullanıcı ve rol tabloları ASP.NET Core Identity tarafından yönetilmektedir.

## 5. REST API

Projede evcil hayvan kayıtlarına erişmek ve bu kayıtlar üzerinde işlem yapmak için REST API geliştirilmiştir.

API uç noktası:

`/api/pets`

| HTTP Metodu | Endpoint | Açıklama |
|---|---|---|
| GET | `/api/pets` | Erişim yetkisi dahilindeki hayvanları listeler. |
| GET | `/api/pets/{id}` | Belirtilen hayvanın detayını getirir. |
| POST | `/api/pets` | Yeni hayvan kaydı oluşturur. |
| PUT | `/api/pets/{id}` | Hayvan kaydını günceller. |
| DELETE | `/api/pets/{id}` | Hayvan kaydını siler. |

API işlemlerinde Entity nesneleri doğrudan döndürülmek yerine DTO sınıfları kullanılmaktadır. Veritabanı sorgularında LINQ ve Entity Framework Core kullanılmıştır.

### Örnek İstek

Yeni bir evcil hayvan kaydı oluşturmak için:

**POST** `/api/pets`

```json
{
  "name": "Pamuk",
  "species": "Cat",
  "breed": "British Shorthair",
  "birthDate": "2023-05-12",
  "gender": "Female",
  "notes": "Regular health check required."
}
```

İşlem başarılı olduğunda API, oluşturulan kaydı ve uygun HTTP durum kodunu döndürür. Yetkisiz veya hatalı istekler için uygun hata durumları kullanılır.

API uçları kimlik doğrulama gerektirir. Kullanıcıların kendi hayvan kayıtlarına erişimi sahiplik kontrolüyle sınırlandırılmıştır. Admin rolü daha geniş yönetim yetkilerine sahiptir.

## 6. Model Context Protocol (MCP) Entegrasyonu

Projede, yapay zekâ istemcilerinin uygulama verileriyle etkileşim kurabilmesi için Model Context Protocol sunucusu geliştirilmiştir.

MCP sunucusu `ModelContextProtocol.AspNetCore` paketi kullanılarak oluşturulmuştur. Sunucu `/mcp` adresinden hizmet verir ve yetkilendirme ile korunur.

Uygulamada bulunan MCP araçları:

| Araç | Açıklama |
|---|---|
| `get_my_pets` | Giriş yapan kullanıcının evcil hayvanlarını listeler. |
| `get_pet_details` | Kullanıcının erişim yetkisi bulunan hayvanın detaylarını getirir. |
| `add_pet` | Yeni evcil hayvan kaydı oluşturur. |
| `get_vaccine_schedule` | Evcil hayvanın aşı geçmişini ve yaklaşan aşılarını getirir. |
| `get_available_veterinarians` | Randevu için veteriner bilgilerini listeler. |
| `create_appointment` | Uygunluk kontrollerini yaparak yeni randevu talebi oluşturur. |

MCP araçları uygulamanın servis katmanını kullanır. Böylece iş kuralları MVC, REST API ve MCP tarafında ayrı ayrı uygulanmaz.

MCP sunucusu VS Code içindeki GitHub Copilot üzerinden test edilmiştir. Evcil hayvan listeleme, aşı takvimi görüntüleme ve randevu oluşturma işlemleri gerçekleştirilmiştir. Ayrıca başka bir kullanıcıya ait hayvan bilgilerine erişim denemesi yetkilendirme kontrolü tarafından engellenmiştir.

## 7. Ekran Görüntüleri

Aşağıdaki ekran görüntüleri uygulamanın temel işlevlerini göstermektedir.

> Görseller `docs/images/` klasöründe tutulacaktır.

### 7.1. Giriş ve Kullanıcı Yönetimi

![Login ekranı](docs/images/login.png)

### 7.2. Evcil Hayvan Yönetimi

![Evcil hayvan listesi](docs/images/pets.png)

### 7.3. Veteriner Yönetimi

![Veteriner listesi](docs/images/veterinarians.png)

### 7.4. Veteriner Çalışma Saatleri

![Veteriner çalışma saatleri](docs/images/working-hours.png)

### 7.5. Randevu Yönetimi

![Randevu listesi](docs/images/appointments.png)

### 7.6. Randevu Uygunluk Kontrolü

![Çalışma saati dışında randevu uyarısı](docs/images/appointment-validation.png)

### 7.7. MCP – Randevu Oluşturma

![MCP appointment creation](docs/images/mcp-appointment.png)

### 7.8. MCP – Evcil Hayvan, Aşı ve Veteriner Sorgulama

![MCP pet, vaccine and veterinarian queries](docs/images/mcp-pets-vaccines-availability.png)

## 8. Güvenlik ve Yetkilendirme

- ASP.NET Core Identity ile kullanıcı kimlik doğrulaması sağlanmıştır.
- Admin, Veterinarian ve Member rollerine göre erişim sınırlandırılmıştır.
- Üyeler yalnızca kendi evcil hayvanlarını ve randevularını görüntüleyebilir.
- Veterinerler yalnızca kendilerine ait randevuları yönetebilir.
- MCP sunucusu yetkilendirme gerektirir.
- MCP araçları kullanıcının erişim yetkisi olmayan verilere erişmesini engeller.
- Form işlemlerinde sunucu tarafı doğrulama ve antiforgery koruması kullanılır.

## 9. Projenin Çalıştırılması

### Gereksinimler

- .NET 10 SDK
- SQL Server LocalDB veya uyumlu bir SQL Server kurulumu
- Visual Studio Code
- C# Dev Kit veya C# eklentisi (önerilir)

### Kurulum

Depoyu bilgisayara klonlayın:

```bash
git clone https://github.com/azcokgeek/veteriner-klinik-sistemi.git
```

Proje klasörüne geçin:

```bash
cd veteriner-klinik-sistemi
```

Bağımlılıkları yükleyin:

```bash
dotnet restore
```

Veritabanı bağlantı ayarlarını kendi ortamınıza göre yapılandırın. Bağlantı bilgileri ve parolalar kaynak kod deposuna eklenmemelidir.

Migration işlemlerini uygulayın:

```bash
dotnet ef database update
```

Projeyi çalıştırın:

```bash
dotnet run
```

Uygulamanın adresi çalıştırma ayarlarına göre terminalde görüntülenir.

## 10. Sonuç

Veteriner Kliniği Randevu ve Hasta Takip Sistemi kapsamında kullanıcı yönetimi, evcil hayvan kayıtları, veteriner ve hizmet yönetimi, aşı takibi ve randevu işlemleri tek bir uygulamada bir araya getirilmiştir.

ASP.NET Core MVC, Entity Framework Core ve Identity kullanılarak temel web uygulaması gereksinimleri karşılanmıştır. REST API ile uygulama verilerine programatik erişim sağlanmış, MCP entegrasyonu ile yapay zekâ istemcilerinin belirli işlemleri gerçekleştirebilmesi mümkün hâle getirilmiştir.

Proje, veteriner kliniklerinin temel operasyonlarını dijital ortamda yönetebilecekleri bir sistem oluşturmayı hedeflemektedir.
