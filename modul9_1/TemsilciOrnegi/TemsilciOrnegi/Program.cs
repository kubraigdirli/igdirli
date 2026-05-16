using System;

namespace TemsilciOrnegi
{
    internal class Program
    {
        // 1) Temsilci türü tanımlanıyor
        delegate void Temsilci();

        // String dizisi sıralamak için temsilci
        delegate void SiralamaTemsilcisi(ref string[] dizi);

        static void Main(string[] args)
        {
            // 2) Temsilcinin çağıracağı 3 farklı metot
            Temsilci temsilci = Metot1;
            temsilci += Metot2;
            temsilci += Metot3;

            // 3) Temsilciyi çağırma
            temsilci();

            Console.WriteLine("--------------------");

            // 4) String dizisi oluşturma
            string[] sozluk = { "Elma", "Armut", "Kiraz", "Muz", "Çilek" };

            Console.WriteLine("Sıralanmamış dizi:");
            DiziYazdir(sozluk);

            Console.WriteLine("--------------------");

            // 5) Önce A-Z sonra Z-A sıralama
            SiralamaTemsilcisi sirala = AZSirala;
            sirala += ZASirala;

            sirala(ref sozluk);

            Console.ReadKey();
        }

        static void Metot1()
        {
            Console.WriteLine("Metot 1 çalıştı.");
        }

        static void Metot2()
        {
            Console.WriteLine("Metot 2 çalıştı.");
        }

        static void Metot3()
        {
            Console.WriteLine("Metot 3 çalıştı.");
        }

        static void AZSirala(ref string[] dizi)
        {
            Array.Sort(dizi);

            Console.WriteLine("A-Z sıralama:");
            DiziYazdir(dizi);
        }

        static void ZASirala(ref string[] dizi)
        {
            Array.Reverse(dizi);

            Console.WriteLine("Z-A sıralama:");
            DiziYazdir(dizi);
        }

        static void DiziYazdir(string[] dizi)
        {
            foreach (string eleman in dizi)
            {
                Console.WriteLine(eleman);
            }
        }
    }
}