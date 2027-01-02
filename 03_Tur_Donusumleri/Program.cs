namespace _03_Tur_Donusumleri
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region BİLİNÇLİ TÜR DÖNÜŞÜMÜ
            //****** STRING TİPİ SAYISAL TİPE DÖNÜŞTÜRME ******

            //İki kardeşin yaşları toplamını ekrana yazdırınız.

            //Console.WriteLine("1.Kardeşin Yaşı:");
            //short yas1 = Convert.ToInt16(Console.ReadLine()); //Console.ReadLine() metodu ile string gelen değeri int tipine dönüştürmeliyiz.


            //Console.WriteLine("2.Kardeşin Yaşı:");
            //int yas2 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine(yas1+yas2);


            // Öğrenciden vize ve final notlarını alarak toplamlarını ekrana yazdırınız.

            //Console.WriteLine("Vize Notu:");
            //int vize = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("Final Notu:");
            //int final = Convert.ToInt32(Console.ReadLine());

            //int toplam = vize + final;

            //Console.WriteLine(toplam);

            //Console.WriteLine("Sonuç:" + toplam);

            //Console.WriteLine($"Sonuç:{toplam}"); //String içerisine kod yerleştirmek için kullanılır.


            // ****** SAYISAL TİPİ STRING TİPE DÖNÜŞTÜRME ******

            //int sayi = 100;

            ////string sonuc = Convert.ToString(sayi);
            //string sonuc = sayi.ToString();
            #endregion


            #region BİLİNÇSİZ TÜR DÖNÜŞÜMÜ

            //int sayi = 10;

            //double sayi2 = sayi; //küçük veri tipi büyük veri tipine atandı.


            //BOXING

            //double sayi = 10.5;

            //int sayi2 = (int)sayi; //Büyük veri tipi içindeki değerin küçük bir değer olduğunu boxing yöntemi ile belirttim.


            //Console.WriteLine(sayi2);

            #endregion

        }
    }
}
