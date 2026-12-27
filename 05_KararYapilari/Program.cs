namespace _05_KararYapilari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //KARAR YAPILARI - AKIŞ KONTROL
            /*
             * If - Else if - Else
             * Switch Case             
            
             Kod içerisinde bir karşılaştırma durumunun cevabına göre kodun yönünü belirleme işlemine denir.

            IF - ELSE 

            Birden fazla kontrol durumunda ilk koşul if deyimine yazılır. Alternatif durumlar(koşullar) için else if deyimi kullanılır. Bütün durumlar kontrol edildikten sonra geri kalan durumlar için else deyimi kullanılır.
            If else if bloklarından birinin koşulu true olması durumunda geri kalan durumları kontrol etmez.
             
             */

            //Kullanıcıdan bir sayı alınız. Alınan sayının aralığını ekrana yazdırınız.

            //Console.WriteLine("Bir sayı giriniz:");
            //int sayi = Convert.ToInt32(Console.ReadLine());

            //if(sayi>=0 && sayi < 11) //koşulun TRUE olması durumunda { içerisini çalıştırır.}
            //{
            //    Console.WriteLine("0-10 aralığında");
            //}
            //else if(sayi>10 && sayi < 21)
            //{
            //    Console.WriteLine("11-20 aralığında");
            //}
            //else if(sayi>20 && sayi < 31)
            //{
            //    Console.WriteLine("21-30 aralığında");
            //}
            //else 
            //{
            //    Console.WriteLine("Bilinmeyen aralık");
            //}

            #region Kullanıcıdan alınan bir sayının negatif mi pozitif mi olduğunu ekrana yazdırınız.

            //Console.WriteLine("Bir sayı giriniz:");
            //int sayi = Convert.ToInt32(Console.ReadLine());

            //if (sayi > 0)
            //{
            //    Console.WriteLine("Pozitif");
            //}
            //else if (sayi == 0)
            //{
            //    Console.WriteLine("Sayı 0");
            //}
            //else
            //{
            //    Console.WriteLine("Negatif");
            //}
            #endregion


            #region Haftanın kaçıncı günü olduğunu kullanıcıdan alarak ekrana gün adını yazdırınız.

            //Console.WriteLine("Haftanın Kaçıncı Günü?");
            //int gun = Convert.ToInt32(Console.ReadLine());

            //if (gun == 1)
            //{
            //    Console.WriteLine("Pazartesi");
            //}
            //else if (gun == 2)
            //{
            //    Console.WriteLine("Salı");
            //}
            //else if (gun == 3)
            //{
            //    Console.WriteLine("Çarşamba");
            //}
            //else if (gun == 4)
            //{
            //    Console.WriteLine("Perşembe");
            //}
            //else if (gun == 5)
            //{
            //    Console.WriteLine("Cuma");
            //}
            //else if (gun == 6)
            //{
            //    Console.WriteLine("Cumartesi");
            //}
            //else if (gun == 7)
            //{
            //    Console.WriteLine("Pazar");
            //}
            //else
            //{
            //    Console.WriteLine("Hafta 7 günden oluşur!..");
            //}

            Console.WriteLine("Haftanın Kaçıncı Günü?");
            int gun = Convert.ToInt32(Console.ReadLine());

            if(gun >= 1 && gun <= 7)
            {
                if (gun == 1)
                {
                    Console.WriteLine("Pazartesi");
                }
                else if (gun == 2)
                {
                    Console.WriteLine("Salı");
                }
                else if (gun == 3)
                {
                    Console.WriteLine("Çarşamba");
                }
                else if (gun == 4)
                {
                    Console.WriteLine("Perşembe");
                }
                else if (gun == 5)
                {
                    Console.WriteLine("Cuma");
                }
                else if (gun == 6)
                {
                    Console.WriteLine("Cumartesi");
                }
                else
                {
                    Console.WriteLine("Pazar");
                }
            }
            
            else
            {
                Console.WriteLine("Hafta 7 günden oluşur!..");
            }








            #endregion
        }
    }
}
