namespace _02_Degiskenler_VeriTipleri
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Konsol ekranına bir şey yazdırmak için Console.WriteLine() komutu kullanılır.

            //*** Yazılım dillerinde küçük harf BÜYÜK harf duyarlılığı vardır.

            //Console.WriteLine("Adınız:");
            //string ad = Console.ReadLine(); //Satırı Okur.

            //Console.WriteLine(ad);

            //Console.WriteLine("Adınız:");
            //string adSoyad = Console.ReadLine();

            /*
             **** DEĞİŞKENLER ****
             * Değişkenler yazılım içerisinde bir datayı saklamak, taşımak ve kullanmak için tanımlanan yazılım yapılarıdır.
             * Her değişkenin unique(benzersiz) bir adı olmalıdır.
             * Değişken tanımlanırken mutlaka tutacağı data tipi verilmelidir.
             * Her değişken bir adet veri tutabilir.
             
             ** Değişken İsimlendirme Kuralları
             * yanlışlar: 4sayi, sayi4tane, sayi?, !sayi, ad soyad
             * doğrular:  sayi4, _sayi, sayi_tane, sayi_, adsoyad
             ** Yazılımda kullanılabilir tek özel karakter _ alt çizgidir.
            

            ** CASE SENSITIVE
            *SnakeCase = ad_soyad
            *KebabCase = ad-soyad;
            *CamelCase = adSoyad;
            *UpperCase = ADSOYAD;
            *LowerCase = adsoyad;
            *PascalCase= AdSoyad;

             */

            //string sayi1 = "10";
            //string sayi2 = "20";

            //Console.WriteLine(sayi1+sayi2);



            //int sayi = 10; //int max 10 basamaklı sayıları tutar.
            //long tc = 12345678909;

            //Console.WriteLine(sayi);

            //int sayi1 = 10; //Değişken tanımlama

            //sayi1 = 100; //Değişken değerini revize ettik

            //int sayi2 = 20;

            //Console.WriteLine(sayi1 + sayi2);


            //float sayi1 = 10.5f;
            //double sayi2 = 10.5;

            //decimal sayi = 10;
            //decimal sayi2 = 10.5m;


            //Console.WriteLine(sayi2);

            /*
             **** VERİ TİPLERİ ****
             * Veri tipleri tanımlanan yapının içerisinde hangi türde(sözel,sayısal,mantıksal) data tutacağını belirlememizi sağlar.
             
            * SAYISAL VERİ TİPLERİ
                * Tam Sayı Veri Tipleri : byte,sbyte,short,ushort,int,uint,long,ulong
                 int sayi = 10; //int max 10 basamaklı sayıları tutar.
                 long tc = 12345678909;
                
                * Ondalıklı Sayı Veri Tipleri : float,double
                 float sayi1 = 10.5f;
                 double sayi2 = 10.5;

                * Decimal Veri Tipi: decimal
                    *Tanımlı bütün sayılarıkapsayan en geniş sayısal veri tipidir.
                     decimal sayi = 10;
                     decimal sayi2 = 10.5m;
            
            * SÖZEL VERİ TİPLERİ
                * Char: tek karakter tutar. ' ' tek tırnak ile tanımlanır.   
                    char karkter = 'Y';
                * String: metinsel verileri tutar. " " çift tırnak ile tanımlanır. Belirli bir boyutu yoktur.
                    string ad = "Altan Emre";
             
            * MANTIKSAL VERİ TİPİ : Boolean
                *bool: Sadece karşılaştırma işlemleri sonucunda true veya false ifadelerini tutar.

             */

            //string ad = "Altan"; // String
            //char harf = 'A';    

            //int sonuc = 10 + 5;
            //bool sonuc2 = 10 > 5;

            //Console.WriteLine(sonuc2);

            //string username = "altanemre";

            //Console.WriteLine("Kullanıcı Adı:");
            //string kullaniciAdi = Console.ReadLine();


            //bool sonuc = kullaniciAdi == username; // int sayi=5

            //Console.WriteLine(sonuc);

            //*** SCOPE ALANI ***
            //{ parantezi bir geçerlilik alanı tanımlar. { } içerisine yazıolan değer parantez dışında tanınmaz.
            //{
            //    int sayi = 10;
            //    Console.WriteLine(sayi);
            //}
            //Console.WriteLine(sayi);



            //Daha geniş kapsamlı alanda tanımlanan değişken kendi içerisindeki her yerde kullanılabilir.

            //{ 
            //    int sayi = 10;
            //    {
            //        Console.WriteLine(sayi);
            //    }

            //    Console.WriteLine(sayi);
            //}

            //Console.WriteLine(sayi);



            //{
            //    int sayi = 10; //Değişken tanımlama

            //    sayi = 30; //Değişken değerini revize etme
            //}
            //{
            //    int sayi = 20;
            //}

            //Console.WriteLine(sayi);



            //int sayi1 = 10;
            //double sayi2 = 3;

            //double sonuc = sayi1 / sayi2; //sayılar int olması sebebiyle sonuc tam sayı çıkar.

            //Console.WriteLine(sonuc);


            //int sayi1 = 10;
            //double sayi2 = 5;

            //double sonuc = sayi1 / sayi2; 

            //Console.WriteLine(sonuc);



            //*CONSTANT: const Sabit veri anlamına gelir.


            //const double pi = 3.14;
            //pi = 3; //değişken değeri revize oluyor. const tanımlı değer değiştirilemez.

            //Console.WriteLine(pi);


        }
    }
}
