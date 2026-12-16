# YMH219 - LLM ile Sohbet Botu (Chatbot)

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi ek uygulama ödevi kapsamında geliştirilmiş; yerel çalışan büyük dil modeli servisine (**Ollama REST API**) `HttpClient` ve asenkron programlama (`async/await`) ile bağlanan, konuşma geçmişini hafızada tutarak bağlamı koruyan bir Windows Forms masaüstü sohbet uygulamasıdır.

---

## 🚀 Proje Amacı ve Açıklaması
Bu uygulamanın temel amacı; büyük dil modellerine (`LLM`) POST isteği gönderip JSON yanıtlarını çözümleyerek çok turlu ve bağlamı koruyan bir yapay zekâ sohbet deneyimi sunmaktır. Uygulama:
- Konuşma geçmişini (`List<ChatMessage>`) tutarak önceki mesajların bağlamını korur ve bota takip soruları sorulmasını sağlar.
- Kullanıcıya sistem rolü/talimatı (ör. *YMH219 Ders Asistanı*, *İngilizce Öğretmeni*, *Teknik Uzman*) belirleme imkanı sunar.
- Yerel Ollama servisi üzerinden kurulu modelleri otomatik algılayıp model seçimine izin verir.
- Servis kapalı veya erişilemez durumda olduğunda uygulamayı çökertmeden anlaşılır hata uyarısı gösterir.
- Sohbet geçmişini JSON dosyasına kaydedebilir, tekrar yükleyebilir ve tek tıkla temizleyebilir.

---

## 🛠️ Kullanılan Teknolojiler ve LLM Tercihi
- **Programlama Dili:** C# 13 / .NET 10.0
- **Platform:** Windows Forms (WinForms Desktop)
- **LLM Servis Tercihi:** **Yerel Ollama API** (`http://localhost:11434/api/chat` & `/api/tags`) — *Tamamen ücretsiz, yerel bilgisayarda çalışan, gizlilik dostu ve API anahtarı gerektirmeyen bir mimari olduğu için tercih edilmiştir. Testlerde özellikle akıcı Türkçe performansı için `gemma2:2b` ve çok dilli `llama3.2:latest`, `phi3:latest`, `llava:latest` modelleri kullanılmıştır.*
- **Ağ ve Asenkron İletişim:** `System.Net.Http.HttpClient` (POST isteği), `async` / `await`
- **JSON İşlemleri:** `System.Text.Json` (`JsonSerializer`, `[JsonPropertyName]`)
- **Dosya İşlemleri:** `System.IO.File` (Sohbet geçmişi JSON kaydetme/okuma)
- **Sürüm Kontrolü:** Git & GitHub

---

## 💻 Kurulum ve Çalıştırma Adımları

1. **Depoyu Klonlayın:**
   ```bash
   git clone https://github.com/EcenurUner/YMH219-Chatbot.git
   ```
2. **Yerel Ollama Servisini Hazırlayın:**
   - Bilgisayarınızda **Ollama** uygulamasının kurulu ve çalışır durumda (`http://localhost:11434`) olduğundan emin olun.
   - Kurulu bir model yoksa komut satırından indirin (ör. `ollama pull gemma2:2b` veya `ollama pull llama3.2`).
3. **Projeyi Açın ve Çalıştırın:**
   - `YMH219-Chatbot.sln` veya `.csproj` dosyasını **Visual Studio 2022 / 2026** ile açın ve `F5` ile çalıştırın.
   - Üstteki menüden modeli (`gemma2:2b`) ve bot rolünü seçip sohbete başlayın.

---

## ✨ Uygulamanın Temel Özellikleri ve OOP Mimarisi

Proje, nesne tabanlı programlamanın Sorumlulukların Ayrılığı ve Kapsülleme ilkelerine uygun olarak 3 temel sınıftan oluşmaktadır:

- **`ChatMessage.cs` (Veri & DTO Modelleri):** Sohbet geçmişindeki her bir mesajı (`Role`, `Content`, `Timestamp`) ve Ollama API'sinin beklediği JSON istek/yanıt şemalarını (`OllamaChatRequest`, `OllamaChatResponse`, `OllamaTagsResponse`) kapsüller.
- **`ChatServisi.cs` (Sohbet & API Servis Sınıfı):** Tüm sohbet mantığını kapsülleyen servis sınıfıdır. Konuşma geçmişini yönetir (`conversationHistory`), sistem talimatını başa ekleyerek bağlamı korur, `HttpClient` ile asenkron POST isteği gönderir, ağ hatalarını kontrollü yakalar (hatalı mesajı geçmişten temizler), kurulu modelleri listeler (`GetInstalledModelsAsync`) ve sohbeti JSON dosyasına kaydedip geri yükler (`SaveHistoryToFile` / `LoadHistoryFromFile`).
- **`Form1.cs` (Arayüz & Asenkron Olay Katmanı):** Model seçimi, sistem rolü şablonları, renkli zengin metin sohbet ekranı (`RichTextBox`), Enter tuşu desteği ve asenkron durum bildirimi sunan kullanıcı arayüzüdür.

---

## 📸 Ekran Görüntüleri

### 1. Bağlamı Koruyan Çok Turlu Sohbet Ekranı
Yerel `gemma2:2b` modeli ile ders asistanı rolünde çok turlu konuşma ve önceki mesajdaki ad/ders bilgisinin hatırlanması:
![Çok Turlu Sohbet Ekranı](screenshot1.png)

### 2. Servis Erişilemediğinde Hata Yönetimi
Ollama servisi kapalı olduğunda uygulamanın kilitlenmeden/çökmeden kullanıcıya anlaşılır hata mesajı göstermesi:
![Servis Hatası Kontrolü](screenshot2.png)

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları
- Yerel dil modellerinin yanıt hızı ve Türkçe dil akıcılığı seçilen modele (`gemma2:2b`, `llama3.2` vb.) ve bilgisayarın donanım (RAM/CPU/GPU) kapasitesine bağlıdır.
- Mevcut sürümde tüm yanıt tamamlandığında ekrana basılmaktadır (`stream: false`); gelecek sürümlerde kelime kelime anlık akış (`stream: true`) desteği eklenebilir.

---

## 👤 Öğrenci Bilgileri
- **Ad Soyad:** Ecenur Üner
- **Öğrenci No:** [250541078]
- **Ders:** Nesne Tabanlı Programlama (YMH 219)