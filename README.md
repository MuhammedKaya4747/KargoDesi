# Kargo Desi ve Ücret Hesaplama

BLI 1117 Programlama Temelleri dersi ekip projesi. C# ile yazılmış bir konsol uygulamasıdır.

## Ne yapar?

- Gönderici, alıcı, ölçü ve aktarma bölgesi bilgisiyle kargo kaydeder
- Desiyi hesaplar, paketi Küçük / Orta / Büyük olarak sınıflandırır
- Kargoları listeler, takip no veya alıcı adına göre arar
- Kargoları ücrete göre sıralar
- Toplam ciroyu gösterir
 - Kargoları paket sınıfına göre filtreler
   - En pahalı kargoyu gösterir

Veriler dizilerde tutulur, program kapanınca silinir.

## Hesaplama

`desi = (en × boy × yükseklik) / 3000`

| Desi | Sınıf | Taban ücret |
|---|---|---|
| 5 ve altı | Küçük | 100 TL |
| 5 üstü, 20 ve altı | Orta | 200 TL |
| 20 üstü | Büyük | 350 TL |

Mesafe ücreti öz yinelemeli metotla hesaplanır. Örneğin 3 bölge: 30 + 20 + 10 = 60 TL.

## Çalıştırma

`KargoDesi.sln` dosyasını Visual Studio ile açın ve F5'e basın.

## Akış diyagramları

![Ana program](docs/akis-ana-program.png)
![Kargo ekle](docs/akis-kargo-ekle.png)
![Mesafe ücreti](docs/akis-mesafe-ucreti.png)
