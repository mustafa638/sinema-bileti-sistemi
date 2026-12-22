# Sinema Bileti Fiyatlandırma ve Seans Satış Sistemi

Manisa Celal Bayar Üniversitesi — Kırkağaç Meslek Yüksekokulu  
**BLI 1117 Programlama Temelleri** dersi kapsamında C# konsol uygulaması olarak geliştirilmiş ekip projesidir.

## Özellikler
- **Yaş ve Seans İndirimi:** Sabit tam bilet fiyatı (200 TL) üzerinden 12 yaş altına %50, 60 yaş üstüne %25 ve sabah 11.30 öncesi seanslara ardışık %20 indirim uygular.
- **Dizi Tabanlı Veri Yönetimi:** İzleyici adları, salon kodları ve bilet tutarları dizilerde tutulur.
- **İzleyici Arama:** `string` metotları (`Trim`, `ToLower`, `Contains`) ile izleyici adına göre bilet sorgulama yapar.
- **Salon Bazlı Hasılat:** `foreach` döngüsü ile S1, S2 ve S3 salonlarının bilet adetlerini ve hasılatlarını raporlar.
- **Özyinelemeli (Recursive) Hesaplama:** Toplam hasılatı ve bilet adedine göre kademeli sadakat indirimini recursive metotlarla hesaplar.

## Çalıştırma
```bash
dotnet run
```

## Ekip Üyeleri
1. **Mustafa Daşkıran** (Depo Sahibi) — `@mustafa638`
2. **Kübra Tombul** — Bilet Arama ve Salon Hasılat Modülleri
3. **İrem Seda Gül** — Özyinelemeli (Recursive) Hesaplama ve Dokümantasyon
