# 🎙️ Speech-to-Text / Text-to-Speech

> YMH219 — Nesne Tabanlı Programlama Uygulama Ödevi

## 📖 Proje Açıklaması

C# ve Windows Forms kullanılarak geliştirilen ses ve metin dönüştürme uygulamasıdır. Kullanıcının yazdığı metni seslendirmeyi ve mikrofondan alınan konuşmayı metne dönüştürmeyi amaçlar.

## 🛠️ Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Programlama dili |
| .NET | Uygulama altyapısı |
| Windows Forms | Kullanıcı arayüzü |
| Vosk | Konuşma tanıma |
| NAudio | Mikrofon erişimi |
| System.Speech | Metin seslendirme |
| Visual Studio | Geliştirme ortamı |

## ✨ Uygulamanın Özellikleri

- Metni seslendirme
- Seslendirmeyi duraklatma
- Seslendirmeye devam etme
- Seslendirmeyi durdurma
- Seslendirme hızını ayarlama
- Türkçe konuşmayı metne dönüştürme
- Mikrofon dinlemesini başlatma ve durdurma
- Metin alanlarını temizleme
- Metni TXT dosyasına kaydetme
- İşlem durumunu gösterme
- Hata yönetimi

## 🚀 Kurulum ve Çalıştırma

1. GitHub üzerinden projeyi indirin.
2. Çözüm dosyasını Visual Studio ile açın.
3. Gerekli NuGet paketlerini geri yükleyin.
4. Türkçe Vosk dil modelini aşağıdaki adresten indirin:

https://alphacephei.com/vosk/models/vosk-model-small-tr-0.3.zip

5. ZIP dosyasını ayıklayın.
6. Model klasörünü aşağıdaki konuma yerleştirin:

`C:\VoskModels\vosk-model-small-tr-0.3`

7. F5 tuşuna basarak uygulamayı çalıştırın.

## 📸 Ekran Görüntüleri

### Text-to-Speech

![Metni Seslendirme](YMH219-SpeechApp/screenshots/text-to-speech.png)

### Speech-to-Text

![Konuşmayı Metne Dönüştürme](YMH219-SpeechApp/screenshots/speech-to-text.png)

## 📌 Bilinen Sınırlamalar

- Türkçe seslendirme Windows'ta bulunan ses paketlerine bağlıdır.
- Konuşma tanıma için Vosk dil modeli gereklidir.
- Konuşma tanıma doğruluğu mikrofon kalitesine ve ortam gürültüsüne bağlıdır.
- Uygulama Windows ortamı için geliştirilmiştir.

## 👩‍💻 Öğrenci Bilgileri

| Bilgi | Açıklama |
|---|---|
| Ad Soyad | CEMİLE AKAY |
| Öğrenci No | 250541099 |
| Ders | YMH219 - Nesne Tabanlı Programlama |
