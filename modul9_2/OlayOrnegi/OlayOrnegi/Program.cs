using System;
using System.Collections.Generic;

namespace OlayOrnegi
{
    class Urun
    {
        public string Ad { get; set; }
        public double Fiyat { get; set; }

        public Urun(string ad, double fiyat)
        {
            Ad = ad;
            Fiyat = fiyat;
        }
    }

    class Sepet
    {
        public List<Urun> Urunler = new List<Urun>();

        public event EventHandler UrunEklendi;

        public void UrunEkle(Urun urun)
        {
            Urunler.Add(urun);

            if (UrunEklendi != null)
            {
                UrunEklendi(this, EventArgs.Empty);
            }
        }

        public double ToplamTutar()
        {
            double toplam = 0;

            foreach (Urun urun in Urunler)
            {
                toplam += urun.Fiyat;
            }

            return toplam;
        }
    }

    class Makine
    {
        public event EventHandler SicaklikYukseldi;

        public void Calistir()
        {
            Random rastgele = new Random();

            for (int i = 0; i < 10; i++)
            {
                int sicaklik = rastgele.Next(900, 1100);

                Console.WriteLine("Sıcaklık: " + sicaklik);

                if (sicaklik > 1000)
                {
                    if (SicaklikYukseldi != null)
                    {
                        SicaklikYukseldi(this, EventArgs.Empty);
                    }

                    break;
                }
            }
        }

        public void Kapat()
        {
            Console.WriteLine("Makine kapatıldı!");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Sepet sepet = new Sepet();

            sepet.UrunEklendi += Sepet_UrunEklendi;

            sepet.UrunEkle(new Urun("Telefon", 15000));
            sepet.UrunEkle(new Urun("Kulaklık", 1200));
            sepet.UrunEkle(new Urun("Kılıf", 300));

            Console.WriteLine("--------------------");

            Makine makine = new Makine();

            makine.SicaklikYukseldi += Makine_SicaklikYukseldi;

            makine.Calistir();

            Console.ReadKey();
        }

        static void Sepet_UrunEklendi(object sender, EventArgs e)
        {
            Sepet sepet = (Sepet)sender;

            Console.WriteLine("Ürün eklendi. Toplam tutar: " + sepet.ToplamTutar() + " TL");
        }

        static void Makine_SicaklikYukseldi(object sender, EventArgs e)
        {
            Makine makine = (Makine)sender;

            makine.Kapat();
        }
    }
}