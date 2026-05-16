using System;

namespace ParamsOrnek
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int toplamen = Program.toplam(9, 4, 5, 6, 19);

            Console.WriteLine("Sonuç: " + toplamen);

            Console.Read();
        }

        public static int toplam(params int[] paramList)
        {
            int c = paramList[0]; // en küçük sayı
            int d = paramList[0]; // en büyük sayı

            // En küçük sayıyı bulma
            foreach (int i in paramList)
            {
                if (i < c)
                {
                    c = i;
                }
            }

            // En büyük sayıyı bulma
            foreach (int i in paramList)
            {
                if (i > d)
                {
                    d = i;
                }
            }

            return c + d;
        }
    }
}