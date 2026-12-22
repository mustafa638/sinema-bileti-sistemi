using System;

namespace SinemaBiletiSistemi
{
    class Program
    {
        // Sabit tam bilet fiyatı
        const double TAM_BILET_FIYATI = 200.0;
        const int MAKSIMUM_BILET = 100;

        // Satılan biletleri tutan diziler
        static string[] izleyiciAdlari = new string[MAKSIMUM_BILET];
        static string[] salonKodlari = new string[MAKSIMUM_BILET];
        static double[] biletTutarlari = new double[MAKSIMUM_BILET];
        static int satilanBiletSayisi = 0;

        static void Main(string[] args)
        {
            bool devam = true;

            while (devam)
            {
                Console.WriteLine("\n=== SİNEMA BİLETİ SATIŞ SİSTEMİ ===");
                Console.WriteLine("1. Yeni Bilet Satışı");
                Console.WriteLine("2. Bilet Ara (İzleyici Adına Göre)");
                Console.WriteLine("3. Salon Bazlı Hasılat Dökümü");
                Console.WriteLine("4. Toplam Hasılat ve Sadakat İndirimi (Recursive)");
                Console.WriteLine("0. Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        BiletSatisiYap();
                        break;
                    case "2":
                        BiletAra();
                        break;
                    case "3":
                        SalonHasilatDokumu();
                        break;
                    case "4":
                        HasilatVeSadakatRaporu();
                        break;
                    case "0":
                        devam = false;
                        Console.WriteLine("Sistemden çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                        break;
                }
            }
        }

        // Bilet satışını gerçekleştiren metot
        static void BiletSatisiYap()
        {
            if (satilanBiletSayisi >= MAKSIMUM_BILET)
            {
                Console.WriteLine("Maksimum bilet kapasitesine ulaşıldı!");
                return;
            }

            Console.Write("İzleyici Adı Soyadı: ");
            string ad = Console.ReadLine();

            int yas;
            while (true)
            {
                Console.Write("İzleyici Yaşı: ");
                if (int.TryParse(Console.ReadLine(), out yas) && yas > 0 && yas < 120)
                    break;
                Console.WriteLine("Geçerli bir yaş giriniz (1-119).");
            }

            Console.Write("Salon Kodu (Örn: S1, S2, S3): ");
            string salon = Console.ReadLine().ToUpper();

            Console.Write("Seans sabah 11.30 öncesi mi? (E/H): ");
            string sabahMi = Console.ReadLine().ToUpper();
            bool sabahSeansi = (sabahMi == "E");

            double odenecekTutar = IndirimliFiyatHesapla(yas, sabahSeansi);

            izleyiciAdlari[satilanBiletSayisi] = ad;
            salonKodlari[satilanBiletSayisi] = salon;
            biletTutarlari[satilanBiletSayisi] = odenecekTutar;
            satilanBiletSayisi++;

            Console.WriteLine($"Bilet satıldı! Ödenecek Tutar: {odenecekTutar:F2} TL");
        }

        // Yaş ve sabah seansına göre ardışık indirim hesaplayan metot
        static double IndirimliFiyatHesapla(int yas, bool sabahSeansi)
        {
            double fiyat = TAM_BILET_FIYATI;

            if (yas < 12)
            {
                fiyat *= 0.50; // %50 çocuk indirimi
            }
            else if (yas > 60)
            {
                fiyat *= 0.75; // %25 60+ yaş indirimi
            }

            if (sabahSeansi)
            {
                fiyat *= 0.80; // %20 sabah seansı indirimi (ardışık uygulanır)
            }

            return fiyat;
        }

        // String metotları ile izleyici adına göre bilet arama
        static void BiletAra()
        {
            if (satilanBiletSayisi == 0)
            {
                Console.WriteLine("Henüz satılmış bilet bulunmuyor.");
                return;
            }

            Console.Write("Aranacak izleyici adını giriniz: ");
            string aranan = Console.ReadLine().Trim().ToLower();
            bool bulundu = false;

            Console.WriteLine("\n--- Arama Sonuçları ---");
            for (int i = 0; i < satilanBiletSayisi; i++)
            {
                if (izleyiciAdlari[i].ToLower().Contains(aranan))
                {
                    Console.WriteLine($"Bilet #{i + 1} | İzleyici: {izleyiciAdlari[i]} | Salon: {salonKodlari[i]} | Tutar: {biletTutarlari[i]:F2} TL");
                    bulundu = true;
                }
            }

            if (!bulundu)
            {
                Console.WriteLine("Bu isimle eşleşen bilet bulunamadı.");
            }
        }

        // Foreach döngüsü ile salon bazlı hasılat dökümü
        static void SalonHasilatDokumu()
        {
            if (satilanBiletSayisi == 0)
            {
                Console.WriteLine("Henüz satılmış bilet bulunmuyor.");
                return;
            }

            string[] salonlar = { "S1", "S2", "S3" };
            Console.WriteLine("\n--- Salon Bazlı Hasılat Dökümü ---");

            foreach (string salon in salonlar)
            {
                double salonToplami = 0;
                int salonBiletAdedi = 0;

                for (int i = 0; i < satilanBiletSayisi; i++)
                {
                    if (salonKodlari[i] == salon)
                    {
                        salonToplami += biletTutarlari[i];
                        salonBiletAdedi++;
                    }
                }

                Console.WriteLine($"Salon {salon} -> Satılan Bilet: {salonBiletAdedi} | Toplam Hasılat: {salonToplami:F2} TL");
            }
        }

        // Özyinelemeli (Recursive) toplam hasılat ve sadakat indirimi raporu
        static void HasilatVeSadakatRaporu()
        {
            if (satilanBiletSayisi == 0)
            {
                Console.WriteLine("Henüz satılmış bilet bulunmuyor.");
                return;
            }

            double toplamHasilat = ToplamHasilatRecursive(0);
            double sadakatIndirimi = SadakatIndirimiRecursive(satilanBiletSayisi);
            double netHasilat = toplamHasilat - sadakatIndirimi;

            Console.WriteLine("\n--- Toplam Hasılat ve Sadakat İndirimi Raporu ---");
            Console.WriteLine($"Toplam Satılan Bilet Adedi : {satilanBiletSayisi}");
            Console.WriteLine($"Brüt Toplam Hasılat        : {toplamHasilat:F2} TL");
            Console.WriteLine($"Kademeli Sadakat İndirimi  : {sadakatIndirimi:F2} TL");
            Console.WriteLine($"Net Hasılat                : {netHasilat:F2} TL");
        }

        // Dizideki bilet tutarlarını özyinelemeli (recursive) toplayan metot
        static double ToplamHasilatRecursive(int indeks)
        {
            if (indeks >= satilanBiletSayisi)
                return 0;

            return biletTutarlari[indeks] + ToplamHasilatRecursive(indeks + 1);
        }

        // Bilet sayısına göre kademeli sadakat indirimi hesaplayan recursive metot
        static double SadakatIndirimiRecursive(int biletAdedi)
        {
            if (biletAdedi <= 1)
                return 0;

            // Her ek bilet için kademeli 5 TL sadakat indirimi birikir
            return 5.0 + SadakatIndirimiRecursive(biletAdedi - 1);
        }
    }
}
