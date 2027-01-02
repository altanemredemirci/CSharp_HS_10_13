namespace _05_KararYapilari
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //KARAR YAPILARI - AKIŞ KONTROL - CONDITIONS
            /*
             * If - Else if - Else
             * Switch Case             
            
             Kod içerisinde bir karşılaştırma durumunun cevabına göre kodun yönünü belirleme işlemine denir.

            */
            #region IF - ELSE 
            /*
            Birden fazla kontrol durumunda ilk koşul if deyimine yazılır. Alternatif durumlar(koşullar) için else if deyimi kullanılır. Bütün durumlar kontrol edildikten sonra geri kalan durumlar için else deyimi kullanılır.
            If else if bloklarından birinin koşulu true olması durumunda geri kalan durumları kontrol etmez.
             
             */

            //Kullanıcıdan bir sayı alınız. Alınan sayının aralığını ekrana yazdırınız.

            //Console.WriteLine("Bir sayı giriniz:");
            //int sayi = Convert.ToInt32(Console.ReadLine());

            //if (sayi >= 0 && sayi < 11) //koşulun TRUE olması durumunda { içerisini çalıştırır.}
            //{
            //    Console.WriteLine("0-10 aralığında");
            //}
            //else if (sayi > 10 && sayi < 21)
            //{
            //    Console.WriteLine("11-20 aralığında");
            //}
            //else if (sayi > 20 && sayi < 31)
            //{
            //    Console.WriteLine("21-30 aralığında");
            //}
            //else
            //{
            //    Console.WriteLine("Bilinmeyen aralık");
            //}

            #region Kullanıcıdan alınan bir sayının negatif mi pozitif mi olduğunu ekrana yazdırınız.

            //Console.WriteLine("Bir sayı giriniz:");
            ////int sayi = Convert.ToInt32(Console.ReadLine());
            //int sayi = int.Parse(Console.ReadLine());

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

            //Console.WriteLine("Haftanın Kaçıncı Günü?");
            //int gun = Convert.ToInt32(Console.ReadLine());

            //if (gun >= 1 && gun <= 7)
            //{
            //    if (gun == 1)
            //    {
            //        Console.WriteLine("Pazartesi");
            //    }
            //    else if (gun == 2)
            //    {
            //        Console.WriteLine("Salı");
            //    }
            //    else if (gun == 3)
            //    {
            //        Console.WriteLine("Çarşamba");
            //    }
            //    else if (gun == 4)
            //    {
            //        Console.WriteLine("Perşembe");
            //    }
            //    else if (gun == 5)
            //    {
            //        Console.WriteLine("Cuma");
            //    }
            //    else if (gun == 6)
            //    {
            //        Console.WriteLine("Cumartesi");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Pazar");
            //    }
            //}

            //else
            //{
            //    Console.WriteLine("Hafta 7 günden oluşur!..");
            //}








            #endregion


            #region Kullanıcıdan kullanıcı adı ve parola bilgisini isteyiniz. Kullanıcı adı admin ve parola ise 12345 girildiyse Sisteme giriş başarılı mesajı vereceğiz.

            //basla:
            //    Console.WriteLine("Kullanıcı Adı:");
            //    string kullaniciAdi = Console.ReadLine();

            //    Console.WriteLine("Şifre:");
            //    string password = Console.ReadLine();

            //    if(kullaniciAdi == "admin" && password == "12345")
            //    {
            //        Console.WriteLine("Giriş Başarılı!");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Giriş Bilgileriniz Hatalı!");
            //        goto basla;
            //    }


            #endregion
            #region Kullanıcıdan aylık gelirini isteyiniz. Aylık geliri 50000 ve üzerinde ise %12 vergi alınacak. Aylık geliri 50000 altında ise %9 vergi alınacak


            //Console.WriteLine("Aylık Gelir:");
            //double gelir = Convert.ToDouble(Console.ReadLine());

            //if (gelir >= 50000)
            //{
            //    gelir = gelir * 0.88; //0.88 %12 vergi düşülmüş geliri verir.
            //}
            //else
            //{
            //    gelir = gelir * 0.91;
            //}

            //Console.WriteLine("Aylık Gelir:"+gelir);


            //Console.WriteLine("Aylık Gelir:");
            //double gelir = Convert.ToDouble(Console.ReadLine());

            //if (gelir >= 50000)
            //{
            //    Console.WriteLine("Gelir:"+(gelir*0.88));
            //}
            //else
            //{
            //    Console.WriteLine("Gelir:" + (gelir * 0.91));
            //}
            #endregion

            #region Kullanıcıdan 2 adet sayı alınız. Sayılardan büyük olandan küçük olanı çıkararak farkı ekrana yazdırınız.

            //Console.WriteLine("1.sayıyı giriniz");
            //int sayi1 = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("2.sayıyı giriniz");
            //int sayi2 = Convert.ToInt32(Console.ReadLine());

            //if(sayi1>sayi2)
            //{
            //    Console.WriteLine("Sonuç:"+(sayi1-sayi2));
            //}
            //else
            //{
            //    Console.WriteLine("Sonuç:"+(sayi2-sayi1));
            //}

            #endregion
            #region Kullanıcıdan yaşını isteyiniz
            /*
            0-12 yaş arasında Çocuk
            13-19 yaş arasında Genç
            20-64 yaş arasında Yetişkin
            65-120 arasında Yaşlı
            Girilen değer bu aralık dışında ise "Geçersiz yaş girdiniz" uyarısı verelim.
             */

            //Console.WriteLine("Yaş:");
            //int age = Convert.ToInt32(Console.ReadLine());

            //if(age>=0 && age < 13)
            //{
            //    Console.WriteLine("Çocuk");
            //}
            //else if (age>12 && age < 20)
            //{
            //    Console.WriteLine("Genç");
            //}
            //else if (age > 19 && age < 65)
            //{
            //    Console.WriteLine("Yetişkin");
            //}
            //else if (age > 64 && age < 121)
            //{
            //    Console.WriteLine("Yaşlı");
            //}
            //else
            //{
            //    Console.WriteLine("Yaş aralığı hatalı!!");
            //}



            #endregion

            #region Öğrenciden vize ve final notlarını isteyiniz.Girilen vize ve final notlarından ortalamayı hesaplayınız.
            /*
             0-24 FF
            25-44 DD
            45-54 DC
            55-69 CC
            70-84 BB
            85-100 AA

          Vize ve final notları 0-100 aralığında değilse tekrar istensin.
             */

            //vize:
            //    Console.WriteLine("Vize:");
            //    int vize = Convert.ToInt32(Console.ReadLine());

            //    if(vize<0 || vize > 100)
            //    {
            //        Console.WriteLine("Vize notu hatalı!");
            //        goto vize;
            //    }
            //    else
            //    {
            //    final:
            //        Console.WriteLine("Final:");
            //        int final = Convert.ToInt32(Console.ReadLine());

            //        if(final<0 || final > 100)
            //        {
            //            Console.WriteLine("Final notu hatalı!");
            //            goto final;
            //        }


            //        double ortalama = (vize + final) / 2.0;

            //        if(ortalama>=0 && ortalama < 25)
            //        {
            //            Console.WriteLine("FF");
            //        }
            //        else if(ortalama>24 && ortalama < 45)
            //        {
            //            Console.WriteLine("DD");
            //        }
            //        else if (ortalama > 44 && ortalama < 55)
            //        {
            //            Console.WriteLine("DC");
            //        }
            //        else if (ortalama > 54 && ortalama < 70)
            //        {
            //            Console.WriteLine("CC");
            //        }
            //        else if (ortalama > 69 && ortalama < 85)
            //        {
            //            Console.WriteLine("BB");
            //        }
            //        else
            //        {
            //            Console.WriteLine("AA");
            //        }
            //    }


            #endregion
            #region Kullanıcıdan 2 ürün fiyatı isteyin. Bu ürünlerin fiyat toplamı 2500'ü geçerse ucuz olan ürüne %25 indirim uygulayarak ödemeyi ekrana yazdırınız

            //Console.WriteLine("1.ürün fiyatı:");
            //double fiyat1 = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("2.ürün fiyatı:");
            //double fiyat2 = Convert.ToDouble(Console.ReadLine());

            //double toplam = fiyat1 + fiyat2;

            //if (toplam > 2500)
            //{
            //    if (fiyat1 > fiyat2)
            //    {
            //        fiyat2 = fiyat2 * 0.75;
            //    }
            //    else
            //    {
            //        fiyat1 = fiyat1 * 0.75;
            //    }
            //}

            //Console.WriteLine("Ödemeniz:"+(fiyat1+fiyat2));

            #endregion#
            #endregion

            #region SWITCH CASE

            #region Haftanın kaçıncı günü olduğunu kullanıcıdan alarak ekrana gün adını yazdırınız.

            Console.WriteLine("Haftanın Kaçıncı Günü?");
            int gun = Convert.ToInt32(Console.ReadLine());

            switch (gun)
            {
                case 1:
                    Console.WriteLine("Pazartesi");
                    break;

                case 2:
                    Console.WriteLine("Salı");
                    break;

                case 3:
                    Console.WriteLine("Çarşamba");
                    break;

                case 4:
                    Console.WriteLine("Perşembe");
                    break;

                case 5:
                    Console.WriteLine("Cuma");
                    break;

                case 6:
                    Console.WriteLine("Cumartesi");
                    break;

                case 7:
                    Console.WriteLine("Pazar");
                    break;

                default:
                    Console.WriteLine("Hafta 7 günden oluşur.");
                    break;
            }  

            #endregion


            #endregion
        }
    }
}
