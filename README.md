# YMH219-Translator - Çok Dilli Sözlük ve Çeviri Uygulaması

**Öğrenci Adı Soyadı:** Aslıhan İlhan  
**Öğrenci Numarası:** 250541098  
**Ders:** Nesne Tabanlı Programlama (YMH 219)

## Proje Amacı
Bu proje, C# .NET Windows Forms ortamında geliştirilmiş; harici bir çeviri web servisine (API) asenkron (`async/await`) olarak bağlanarak kullanıcının girdiği metni seçilen hedef dile çeviren ve `System.Text.Json` ile yanıtları çözümleyen bir masaüstü uygulamasıdır.

## Kullanılan Teknolojiler ve NuGet Paketleri
* **Dil ve Çatı:** C# / .NET Windows Forms
* **Çeviri Servisi:** MyMemory Translation API (Ücretsiz ve API anahtarı gerektirmeyen yapı)
* **Kütüphaneler:** `System.Net.Http` (`HttpClient`), `System.Text.Json`

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın: `git clone https://github.com/aslihanilhan/YMH219-Translator.git`
2. Klasör içerisindeki `YMH219-Translator.sln` dosyasını Visual Studio ile açın.
3. Aktif internet bağlantısı olduğundan emin olun ve `F5` tuşuna basarak uygulamayı çalıştırın.

## Uygulamanın Temel Özellikleri
* 7 farklı dil arasında çift yönlü çeviri desteği.
* `async/await` yapısı sayesinde çeviri işlemi sırasında kullanıcı arayüzünün donmaması.
* Çeviri işlemlerinin `CeviriServisi` sınıfında kapsüllenmesi (OOP prensipleri).
* İnternet bağlantısı kesildiğinde veya boş metin girildiğinde programın çökmesini engelleyen kullanıcı dostu hata mesajları.

## Ekran Görüntüleri
### 1. Başarılı Çeviri İşlemi
![Başarılı Çeviri](ekran1.png)

### 2. Çevrimdışı / Hata Yönetimi Durumu
![Hata Durumu](ekran2.png)

## Bilinen Sınırlamalar
* Kullanılan ücretsiz MyMemory API servisinin günlük anonim karakter çeviri sınırı bulunmaktadır ve aktif internet bağlantısı gerektirir.
