using System;
using System.Globalization;
using System.Text;

namespace KargoDesi
{
    class Program
    {
        // Sabitler (const): program boyunca değişmez
        const int KAPASITE = 100;
        const double DESI_BOLENI = 3000;
        const double KUCUK_SINIR = 5;
        const double ORTA_SINIR = 20;
        const double KUCUK_UCRET = 100;
        const double ORTA_UCRET = 200;
        const double BUYUK_UCRET = 350;
        const double BOLGE_UCRETI = 10;

        // Sınıf düzeyindeki değişkenler: bütün metotlar erişebilir (değişken kapsamı).
        // Aynı indeks aynı kargoya aittir: alicilar[2] ile ucretler[2] aynı gönderidir.
        static string[] takipNolar = new string[KAPASITE];
        static string[] gondericiler = new string[KAPASITE];
        static string[] alicilar = new string[KAPASITE];
        static double[] desiler = new double[KAPASITE];
        static double[] ucretler = new double[KAPASITE];
        static int kargoSayisi = 0;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            string secim;
            do
            {
                MenuYazdir();
                secim = (Console.ReadLine() ?? "0").Trim();

                switch (secim)
                {
                    case "1": KargoEkle(); break;
                    case "2": KargolariListele(); break;
                    case "3": KargoAra(); break;
                    case "4": UcreteGoreSirala(); break;
                    case "5": ToplamCiroYazdir(); break;
                    case "6": SinifaGoreFiltrele(); break;
                    case "7": EnPahaliKargoyuYazdir(); break;
                    case "0": Console.WriteLine("Program kapatılıyor..."); break;
                    default: Console.WriteLine("Geçersiz seçim, tekrar deneyin."); break;
                }
            } while (secim != "0");
        }

        static void MenuYazdir()
        {
            string[] secenekler =
            {
                "1 - Kargo ekle",
                "2 - Kargoları listele",
                "3 - Kargo ara",
                "4 - Ücrete göre sırala",
                "5 - Toplam ciro",
                "6 - Sınıfa göre filtrele",
                "7 - En pahalı kargo",
                "0 - Çıkış"
            };

            Console.WriteLine();
            Console.WriteLine("=== KARGO DESİ VE ÜCRET HESAPLAMA ===");
            foreach (string secenek in secenekler)
            {
                Console.WriteLine(secenek);
            }
            Console.Write("Seçiminiz: ");
        }

        // ---------- MENÜ İŞLEMLERİ ----------

        static void KargoEkle()
        {
            if (kargoSayisi >= KAPASITE)
            {
                Console.WriteLine("Kayıt kapasitesi dolu.");
                return;
            }

            // Bu değişkenler yereldir, sadece KargoEkle içinde yaşar.
            string gonderici = MetinOku("Gönderici adı: ");
            string alici = MetinOku("Alıcı adı: ");
            double en = OlcuOku("En (cm): ");
            double boy = OlcuOku("Boy (cm): ");
            double yukseklik = OlcuOku("Yükseklik (cm): ");
            int bolge = BolgeOku("Aktarma bölgesi sayısı (0-20): ");

            double desi = DesiHesapla(en, boy, yukseklik);
            double tabanUcret = TabanUcretBul(desi);
            double mesafeUcreti = MesafeUcretiHesapla(bolge);
            double toplam = tabanUcret + mesafeUcreti;

            takipNolar[kargoSayisi] = "KRG" + (1001 + kargoSayisi);
            gondericiler[kargoSayisi] = gonderici;
            alicilar[kargoSayisi] = alici;
            desiler[kargoSayisi] = desi;
            ucretler[kargoSayisi] = toplam;

            Console.WriteLine();
            Console.WriteLine("Kargo kaydedildi. Takip no: " + takipNolar[kargoSayisi]);
            Console.WriteLine("Desi          : " + desi.ToString("N2") + " (" + PaketSinifiBul(desi) + ")");
            Console.WriteLine("Taban ücret   : " + tabanUcret.ToString("N2") + " TL");
            Console.WriteLine("Mesafe ücreti : " + mesafeUcreti.ToString("N2") + " TL");
            Console.WriteLine("Toplam        : " + toplam.ToString("N2") + " TL");

            kargoSayisi++;
        }

        static void KargolariListele()
        {
            if (kargoSayisi == 0)
            {
                Console.WriteLine("Kayıtlı kargo yok.");
                return;
            }

            BaslikYazdir();
            for (int i = 0; i < kargoSayisi; i++)
            {
                KargoYazdir(i);
            }
        }

        static void KargoAra()
        {
            string aranan = MetinOku("Takip no veya alıcı adı: ");
            int bulunan = 0;

            for (int i = 0; i < kargoSayisi; i++)
            {
                // IndexOf metni bulamazsa -1 döndürür. IgnoreCase: büyük/küçük harf fark etmez.
                bool takipUyuyor = takipNolar[i].Equals(aranan, StringComparison.OrdinalIgnoreCase);
                bool aliciUyuyor = alicilar[i].IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0;

                if (takipUyuyor || aliciUyuyor)
                {
                    if (bulunan == 0)
                    {
                        BaslikYazdir();
                    }
                    KargoYazdir(i);
                    bulunan++;
                }
            }

            Console.WriteLine(bulunan == 0 ? "Eşleşen kargo bulunamadı." : bulunan + " kargo bulundu.");
        }

        static void UcreteGoreSirala()
        {
            if (kargoSayisi == 0)
            {
                Console.WriteLine("Kayıtlı kargo yok.");
                return;
            }

            // Asıl diziler bozulmasın diye kopya üzerinde çalışıyoruz.
            double[] siraliUcretler = new double[kargoSayisi];
            int[] indeksler = new int[kargoSayisi];
            for (int i = 0; i < kargoSayisi; i++)
            {
                siraliUcretler[i] = ucretler[i];
                indeksler[i] = i;
            }

            // Ücretleri küçükten büyüğe sıralar, indeksleri de aynı sırayla taşır.
            Array.Sort(siraliUcretler, indeksler);

            BaslikYazdir();
            foreach (int indeks in indeksler)
            {
                KargoYazdir(indeks);
            }
        }

        static void ToplamCiroYazdir()
        {
            double toplam = 0;
            for (int i = 0; i < kargoSayisi; i++)
            {
                toplam += ucretler[i];
            }

            Console.WriteLine("Kargo sayısı: " + kargoSayisi);
            Console.WriteLine("Toplam ciro : " + toplam.ToString("N2") + " TL");
        }

        static void SinifaGoreFiltrele()
        {
            string sinif = MetinOku("Sınıf (Küçük/Orta/Büyük): ");
            int bulunan = 0;

            for (int i = 0; i < kargoSayisi; i++)
            {
                if (PaketSinifiBul(desiler[i]).Equals(sinif, StringComparison.CurrentCultureIgnoreCase))
                {
                    if (bulunan == 0)
                    {
                        BaslikYazdir();
                    }
                    KargoYazdir(i);
                    bulunan++;
                }
            }

            Console.WriteLine(bulunan == 0 ? "Bu sınıfta kargo yok." : bulunan + " kargo bulundu.");
        }

        static void EnPahaliKargoyuYazdir()
        {
            if (kargoSayisi == 0)
            {
                Console.WriteLine("Kayıtlı kargo yok.");
                return;
            }

            int enPahali = 0;
            for (int i = 1; i < kargoSayisi; i++)
            {
                if (ucretler[i] > ucretler[enPahali])
                {
                    enPahali = i;
                }
            }

            BaslikYazdir();
            KargoYazdir(enPahali);
        }

        // ---------- HESAPLAMA METOTLARI ----------

        static double DesiHesapla(double en, double boy, double yukseklik)
        {
            return (en * boy * yukseklik) / DESI_BOLENI;
        }

        static string PaketSinifiBul(double desi)
        {
            if (desi <= KUCUK_SINIR)
            {
                return "Küçük";
            }
            else if (desi <= ORTA_SINIR)
            {
                return "Orta";
            }
            else
            {
                return "Büyük";
            }
        }

        static double TabanUcretBul(double desi)
        {
            switch (PaketSinifiBul(desi))
            {
                case "Küçük": return KUCUK_UCRET;
                case "Orta": return ORTA_UCRET;
                default: return BUYUK_UCRET;
            }
        }

        // ÖZ YİNELEMELİ (RECURSIVE) METOT: kendini bir eksik bölgeyle çağırır.
        // Örnek: 3 bölge -> 30 + 20 + 10 + 0 = 60 TL
        static double MesafeUcretiHesapla(int bolge)
        {
            if (bolge <= 0)
            {
                return 0; // Durma koşulu: olmazsa metot sonsuza kadar kendini çağırır.
            }
            return bolge * BOLGE_UCRETI + MesafeUcretiHesapla(bolge - 1);
        }

        // ---------- GİRİŞ KONTROLLERİ ----------

        static string MetinOku(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                string giris = (Console.ReadLine() ?? "").Trim();
                if (giris.Length > 0)
                {
                    return giris;
                }
                Console.WriteLine("Bu alan boş bırakılamaz.");
            }
        }

        static double OlcuOku(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                // Virgülü noktaya çeviriyoruz ki 12,5 de 12.5 de kabul edilsin.
                string giris = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                double deger;
                bool sayiMi = double.TryParse(giris, NumberStyles.Float, CultureInfo.InvariantCulture, out deger);
                if (sayiMi && deger > 0 && deger <= 500)
                {
                    return deger;
                }
                Console.WriteLine("Hatalı değer! 0'dan büyük, en fazla 500 olan bir sayı girin.");
            }
        }

        static int BolgeOku(string mesaj)
        {
            while (true)
            {
                Console.Write(mesaj);
                int deger;
                if (int.TryParse(Console.ReadLine(), out deger) && deger >= 0 && deger <= 20)
                {
                    return deger;
                }
                Console.WriteLine("Hatalı değer! 0 ile 20 arasında bir tam sayı girin.");
            }
        }

        // ---------- EKRANA YAZDIRMA ----------

        static void BaslikYazdir()
        {
            Console.WriteLine();
            Console.WriteLine("{0,-9}{1,-20}{2,-20}{3,9}  {4,-7}{5,12}",
                "Takip No", "Gönderici", "Alıcı", "Desi", "Sınıf", "Ücret (TL)");
            Console.WriteLine(new string('-', 79));
        }

        static void KargoYazdir(int i)
        {
            Console.WriteLine("{0,-9}{1,-20}{2,-20}{3,9:N2}  {4,-7}{5,12:N2}",
                takipNolar[i], gondericiler[i], alicilar[i], desiler[i], PaketSinifiBul(desiler[i]), ucretler[i]);
        }
    }
}
