namespace _04_Operatorler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region MATEMATİKSEL OPERATÖRLER

            //int sayi = 10;

            //double sayi2 = 10.5;

            //Console.WriteLine(sayi+sayi2);
            //Console.WriteLine(sayi-sayi2);
            //Console.WriteLine(sayi*sayi2);
            //Console.WriteLine(sayi/sayi2);


            //** Mod Alma(%): Bölme işlemi sonucunda kalanı verir.

            //Console.WriteLine(10 % 3);
            //Console.WriteLine(10 % 4);

            #endregion

            #region KIYAS OPERATÖRÜ (? :)

            //Kullanıcıdan bir sayı alınız. Alınan sayı tek mi çift mi ekrana yazdırınız

            //Console.WriteLine("Bir sayı giriniz:");
            //int sayi = Convert.ToInt32(Console.ReadLine());

            //string sonuc = sayi % 2 == 0 ? "Çift" : "Tek"; //işlemi kontrol eder ve sonuç true ise ? sonraki kısmı false ise : 'dan sonraki kısmı çalıştırır.

            //Console.WriteLine(sonuc);


            //int sayi2 = 15;

            //string sonuc2 = sayi2 > 10 ? "10'dan büyüktür" : "10'dan küçüktür";

            //Console.WriteLine(sonuc2);


            //string username = "altanemre";

            //Console.WriteLine("Kullanıcı adı:");
            //string kullaniciAdi = Console.ReadLine();

            //bool sonuc = username == kullaniciAdi ? true : false;

            //Console.WriteLine(sonuc);
            #endregion

            #region ATAMA (=) ve İŞLEMLİ ATAMA OPERATÖRLERİ

            //int sayi = 5; //atama operatörü = 'dir.

            //sayi = sayi + 5; sayi += 5;
            //sayi = sayi - 5; sayi -= 5;
            //sayi = sayi * 5; sayi *= 5;
            //sayi = sayi / 5; sayi /= 5;

            #endregion

            #region BİR ARTTIRMA VE BİR AZALTMA OPERATÖRLERİ

            //int sayi = 5;

            //sayi++; // sayi = sayi+1;

            //sayi--; // sayi = sayi-1;


            //int a = 5;
            //int b = ++a;
            //int c = b++;

            //Console.WriteLine(a);
            //Console.WriteLine(b);
            //Console.WriteLine(c);

            #endregion

            #region KARŞILAŞTIRMA OPERATÖRLERİ
            //Bu operatörün sonucu her zaman true veya false (bool) olarak gelir.
            /*
            <       : küçük
            >       : büyük
            <=      : küçük eşit
            >=      : büyük eşit
            ==      : eşit 
            !=      : eşit değil

             */

            //int a = 10;
            //int b = 5;

            //bool sonuc = a < b;
            //bool sonuc2 = a > b;
            //bool sonuc3 = a >= b;
            //bool sonuc4 = a <= b;
            //bool sonuc5 = a == b;
            //bool sonuc6 = a != b;

            //Console.WriteLine(sonuc6);


            #endregion

            #region ERİŞİM OPERATÖRÜ (.)
            //Belirli bir tanımın altında bulunan özelliklere erişmek için kullanılır.
            //Console.WriteLine();

            //Convert.ToInt16("14");

            #endregion

            #region MANTIKSAL OPERATÖRLER

            #region AND Operatörü (&&)
            //Birden fazla koşulun kontrol edildiği ve işlemin true olması için bütün koşulların true olması gerekiyorsa kullanılır.

            //string username = "altanemre";
            //string password = "123";

            //Console.WriteLine("Kullanıcı Adı:");
            //string kullaniciAdi = Console.ReadLine();

            //Console.WriteLine("Şifre:");
            //string sifre = Console.ReadLine();

            //////Giriş işleminin başarılı olması için hem username hemde password eşleşmelidir.

            //bool giris = kullaniciAdi == username && sifre == password ? true : false;

            //Console.WriteLine("Giriş Durumu:" + giris);


            #endregion


            #region OR Operatörü (||)
            //Birden fazla koşulun kontrol edildiği ve birinin bile doğru olması yeterli olduğu durumlarda kullanılır.

            //string username = "altanemre";
            //string email = "altan@gmail.com";

            ////Başarılı giriş işlemi için kullanıcıadı veya email adresi eşleşmelidir.

            //Console.WriteLine("Username/Email:");
            //string kullanici = Console.ReadLine();


            //string sonuc = username == kullanici || email == kullanici ? "Giriş Başarılı" : "Giriş Başarısız";

            //Console.WriteLine(sonuc);




            //Kullanıcıdan username/email ve password alarak giriş işlemi kodlayınız.

            //string username = "altanemre";
            //string email = "altan@gmail.com";
            //string password = "1";



            //Console.WriteLine("Username/Email:");
            //string kullanici = Console.ReadLine();

            //Console.WriteLine("Password:");
            //string sifre = Console.ReadLine();

            //string sonuc = (kullanici == username || kullanici == email) && password == sifre ? "Giriş Başarılı" : "Giriş Başarısız";


            //Console.WriteLine(sonuc);



            #endregion


            #region NOT Operatörü (!)

            //Bool değerlerde true ifadesi false, false ifadesini true ya dönüştürür. Negatif sayı pozitif sayı olayı değildir.

            //int sayi = 5;

            //bool sonuc = 5 < 4;

            //Console.WriteLine(!sonuc);

            #endregion


            //Kullanıcıdan Cinsiyet ve Yaş bilgilerini alınız. Cinsiyeti kadın ise ehliyet almak için 25 ve üzeri yaş, Erkek ise 18 ve üzeri yaşında olması yeterlidir.

            //ToLower():string değeri küçük harfe çevirir.
            //ToUpper():string değeri büyük harfe çevirir.


            //Console.WriteLine("Cinsiyet:");
            //string cinsiyet = Console.ReadLine().ToLower();

            //Console.WriteLine("Yaş:");
            //int yas = Convert.ToInt32(Console.ReadLine());

            //bool sonuc = (cinsiyet == "kadın" && yas >= 25) || (cinsiyet == "erkek" && yas >= 18) ? true : false;

            //Console.WriteLine("Ehliyet alabilir:" + sonuc);

            #endregion



        }
    }
}
