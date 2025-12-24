# 🤖 LLM Tabanlı Chatbot Asistanı - Dönem Ödevi

Bu proje, Google'ın **Gemini 2.5 Flash** yapay zeka modelini kullanarak geliştirilmiş, masaüstü tabanlı bir sohbet robotudur. Proje, modern API entegrasyonu ve güvenli anahtar (API Key) yönetimi prensipleri gözetilerek C# dili ile hazırlanmıştır.

## 🔒 Güvenlik Mimarisi
Proje, hassas verilerin (API Key) kod içerisine gömülmesini (Hard-coding) engellemek amacıyla harici bir konfigürasyon dosyası kullanır.
* **secrets.config:** API anahtarı bu dosyada saklanır ve `.gitignore` dosyasına eklenerek veri sızıntısı önlenir.

## ⚡ Özellikler
* **Google Gemini 2.5 Entegrasyonu:** En güncel ve hızlı LLM modellerinden biri olan Flash modeli kullanılmıştır.
* **HTTP İstek Yönetimi:** RESTful API çağrıları `HttpClient` sınıfı ile asenkron olarak yönetilir.
* **Dinamik JSON İşleme:** Üçüncü parti kütüphane bağımlılığını azaltmak için özel metin işleme algoritmaları kullanılmıştır.
* **Kullanıcı Dostu Arayüz:** Basit ve odaklanmış sohbet arayüzü.

## 🛠 Kurulum ve Çalıştırma
1.  Projeyi Visual Studio ile açın.
2.  Ana dizinde `secrets.config` adında bir dosya oluşturun.
3.  Dosya içeriğine API anahtarınızı şu formatta ekleyin:
    `API_KEY=AIzaSyB....` (Kendi anahtarınız)
4.  Uygulamayı başlatın (F5).

## 💻 Teknolojiler
* **Dil:** C# (.NET)
* **API:** Google Generative AI (Gemini)
* **UI:** Windows Forms
