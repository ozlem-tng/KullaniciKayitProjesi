# Uptime Monitor Projesi

Bu proje, web sitelerinin ve sunucuların uptime durumunu izlemek için geliştirilmiş bir ASP.NET Core MVC uygulamasıdır.

## Özellikler

- 🔐 **JWT Authentication** - Güvenli kullanıcı giriş/kayıt sistemi
- 📊 **MongoDB** - NoSQL veritabanı ile veri saklama
- 🎨 **Tailwind CSS** - Modern ve responsive tasarım
- ⏰ **Gerçek Zamanlı İzleme** - 5 dakikada bir otomatik kontrol
- 📈 **Dashboard** - Kullanıcı dostu yönetim paneli
- 🚀 **Background Service** - Sürekli çalışan izleme servisi

## Kurulum

### Gereksinimler

- .NET 9.0 SDK
- MongoDB (yerel veya cloud)
- Node.js (Tailwind CSS için)

### Adımlar

1. **Projeyi klonlayın**

```bash
git clone <repository-url>
cd KullaniciKayitProjesi
```

2. **NuGet paketlerini yükleyin**

```bash
dotnet restore
```

3. **NPM paketlerini yükleyin**

```bash
npm install
```

4. **Tailwind CSS'i build edin**

```bash
npm run build-css
```

5. **MongoDB'yi başlatın**

```bash
# Veya Docker ile
docker run -d -p 27017:27017 --name mongodb mongo:latest
```

6. **Konfigürasyon ayarları**
   \`appsettings.json\` dosyasında aşağıdaki ayarları kendi ortamınıza göre güncelleyin:

```json
{
  "ConnectionStrings": {
    "MongoDb": "mongodb://localhost:27017/UptimeMonitor"
  },
  "JwtSettings": {
    "SecretKey": "your-very-long-secret-key-that-should-be-at-least-32-characters-long",
    "Issuer": "UptimeMonitor",
    "Audience": "UptimeMonitor",
    "ExpiresInMinutes": 60
  }
}
```

7. **Projeyi çalıştırın**

```bash
dotnet run
```

Uygulama \`http://localhost:5157/\` adresinde çalışacaktır.

## Kullanım

### Hesap Oluşturma

1. Ana sayfada "Kayıt Ol" butonuna tıklayın
2. Gerekli bilgileri doldurun
3. Hesabınız otomatik olarak oluşturulacak ve giriş yapılacak

### Uptime Ekleme

1. Dashboard'da "Yeni Uptime Ekle" butonuna tıklayın
2. Site ismini ve domain/IP adresini girin
3. Sistem otomatik olarak 5 dakikada bir kontrole başlayacak

### Dashboard

- Aktif/inaktif site sayıları
- Son kontrol zamanları
- Yanıt süreleri
- Site durumu (aktif/inaktif)

## Teknik Detaylar

### Veritabanı Şeması

**Users Koleksiyonu:**

- Id (ObjectId)
- Email (string)
- Password (hashed, string)
- FirstName (string)
- LastName (string)
- CreatedAt (DateTime)

**Uptimes Koleksiyonu:**

- Id (ObjectId)
- UserId (ObjectId)
- Domain (string)
- Isim (string)
- IsActive (boolean)
- LastChecked (DateTime)
- CreatedAt (DateTime)
- ResponseTime (int?)
- StatusCode (int?)

### Background Service

\`UptimeMonitoringService\` her 5 dakikada bir çalışır ve:

1. Tüm uptime kayıtlarını alır
2. Her domain/IP'ye HTTP isteği gönderir
3. Yanıt süresini ve durum kodunu ölçer
4. Veritabanını günceller

### Güvenlik

- JWT tokenlar HTTP-only cookie'lerde saklanır
- Şifreler BCrypt ile hashlenir
- HTTPS zorlaması
- Input validation

## Geliştirme

### Tailwind CSS Değişiklikleri

CSS değişiklikleri yaptıktan sonra:

```bash
npm run build-css
```

### Veritabanı Temizleme

MongoDB'yi sıfırlamak için:

```bash
mongo
use UptimeMonitor
db.dropDatabase()
```

## Lisans

Bu proje staj amaçlı geliştirilmiştir. İstediğiniz gibi alıp kullanabilirsiniz.

## Proje Hakkında

Bu proje, ASP.NET Core MVC ve MongoDB teknolojilerini uygulamalı olarak öğrenmek ve web tabanlı sistem izleme süreçlerini deneyimlemek amacıyla geliştirilmiştir.

Geliştirme sürecinde JWT tabanlı kimlik doğrulama, background service yapısı, MongoDB entegrasyonu ve periyodik HTTP kontrolleri üzerinde çalışılmıştır.


