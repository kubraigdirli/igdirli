using System;
using System.Collections;

namespace ArrayListOrnek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ArrayList oluşturma
            ArrayList sayi = new ArrayList();

            // 10 elemanlı dizi tanımlama
            int[] num = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // Dizideki elemanları ArrayList'e ekleme
            for (int i = 0; i < 10; i++)
            {
                sayi.Add(num[i]);
            }

            // 2. indeksteki elemanı silme
            sayi.RemoveAt(2);

            // 5. indekse yeni değer ekleme
            sayi.Insert(5, 2345);

            // Son hali ekrana yazdırma
            for (int i = 0; i < sayi.Count; i++)
            {
                Console.WriteLine(sayi[i]);
            }

            Console.ReadLine();
        }
    }
}