# YMH219-KeyEventLogger

Windows Forms ile geliştirilmiş eğitsel bir klavye olay kaydedicisidir. Uygulama yalnızca kendi penceresi aktifken basılan tuşları ve zaman bilgisini listeler; kayıtlar isteğe bağlı olarak `.txt` dosyasına kaydedilebilir.

## Kapsam ve Güvenlik Sınırı

Bu uygulama gerçek bir keylogger değildir. Yalnızca uygulama penceresi odaktayken olay yakalar. Global keyboard hook, gizli veya arka plan çalışması, başlangıçta otomatik çalışma, parola yakalama, başka uygulamalardan veri toplama ve ağ üzerinden veri gönderme bulunmaz.

## Kullanılan Teknolojiler

- C# / .NET 10
- Windows Forms (KeyDown olayı, KeyPreview)
- System.IO (dosyaya kaydetme)
- Visual Studio, Git ve GitHub

Ek bir NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/amr-mohammed-dev/YMH219-KeyEventLogger.git`
2. `YMH219-KeyEventLogger.slnx` dosyasını Visual Studio ile açın.
3. **Start (▶)** düğmesine basarak çalıştırın.
4. **Başlat** düğmesine basın ve pencere aktifken tuşlara basın.

## Temel Özellikler

- Basılan tuş adı ve saat bilgisinin listede gösterilmesi
- Başlat ve Durdur düğmeleriyle kayıt kontrolü
- Kayıt durumunu gösteren renkli gösterge (Kayıt Aktif / Durduruldu)
- Temizle düğmesiyle kayıtların silinmesi
- Kayıtların `.txt` dosyasına kaydedilmesi
- Boş kayıt ve dosya yazma hatalarında kullanıcıya bilgi verilmesi

## Ekran Görüntüleri

![Kayıt aktif](screenshot1.png)

![Dosyaya kaydetme](screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Yalnızca uygulama penceresi aktifken çalışır.
- Tuş istatistikleri ve tarih filtreleme özelliği yoktur.

## Öğrenci Bilgileri

**Ad Soyad:** Amr Mohammed

**Öğrenci Numarası:** 240541612
