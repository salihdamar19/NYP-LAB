using System;
using System.Collections;
using System.Collections.Immutable;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
/*
    Isim Soyisi: Salih Damar,
    Ogrenci No. 1306250046,
    NYP LAB 2.Hafta Odevi
*/
enum CihazTuru
{
    Lamba,
    Klima,
    GuvenlikSistemi
}

interface IAyarlanabilir
{
    void Ayarla(decimal ayarla);
}

abstract class Cihaz
{
    public int Kimlik{get; private set;}
    string Ad;
    public bool AcikMi{get; private set;}

    public Cihaz(int kimlik, string ad)
    {
        Kimlik = kimlik;
        Ad = ad;
        AcikMi = false;
    }
    

    public void Ac()
    {
        AcikMi = true;
        Console.WriteLine("Cihaz Acildi.");
    }

    public void Kapat()
    {
        AcikMi = false;
        Console.WriteLine("Cihaz kapatildi.");
    }

    public virtual void BilgileriGoster()
    {
        Console.WriteLine($"Kimlik: {Kimlik}");
        Console.WriteLine($"Ad: {Ad}");
        Console.WriteLine($"Cihaz Turu: {GetType().Name}");
        Console.Write($"Durum: ");
        if (AcikMi)
        {
            Console.Write("Acik\n\n");
        }
        else
        {
            Console.Write("Kapali\n\n");
        }

    }
}

class Lamba: Cihaz, IAyarlanabilir
{
    public decimal Parlaklik{get; private set;}
    public Lamba(int kimlik, string ad): base(kimlik, ad)
    {
        Parlaklik = 50;
    }
    public void Ayarla(decimal ayarla)
    {
        if (AcikMi == true)
        {
            if(ayarla <= 100 && ayarla > 0){
                Parlaklik = ayarla;
                Console.WriteLine($"Parlaklik {ayarla} degerine ayarlaniyor.");
            }
            else
            {
                Console.WriteLine("Girilen parlaklik degeri 0-100 arasinda olmali.");
            }
        }
        else
        {
            Console.WriteLine("Cihaz acik degil, ayar uygulanamadi.");
        }
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklik: {Parlaklik}");
    }

}
class Klima: Cihaz, IAyarlanabilir
{
    public decimal HedefSicaklik{get; private set;}
    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }
    public void Ayarla(decimal ayarla)
    {
        if(AcikMi == true)
        {
            if(ayarla >= 16 && ayarla <= 30)
            {
                HedefSicaklik = ayarla;
                Console.WriteLine($"Hedef sicaklik {ayarla} degerine ayarlaniyor.");
            }
            else
            {
                Console.WriteLine("Girilen sicaklik degeri 16-30 arasinda degil, ayar uygulanamadi.");
            }
        }
        else
        {
            Console.WriteLine("Cihaz acik degil ayarlama basarisiz.");
        }
    }
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef Sicaklik: {HedefSicaklik}");
    }
}

class GuvenlikSistemi: Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad){}
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
    }
}

class Program
{

    static void Main()
    {
        int userChoice = 1;
        List<Cihaz> AkilliEv = new List<Cihaz>();

        Lamba salonLamba = new Lamba(001, "Salon Lamba");
        Klima salonKlima = new Klima(002, "Salon Klima");
        GuvenlikSistemi salonKamera = new GuvenlikSistemi(003, "Salon Kamera");
        
        AkilliEv.Add(salonLamba);
        AkilliEv.Add(salonKlima);
        AkilliEv.Add(salonKamera);

        while(userChoice != 0)
        {
            Console.WriteLine("=================MENU=================");
            Console.WriteLine("0.Cikis");
            Console.WriteLine("1.Cihazlari Listele");
            Console.WriteLine("2.Cihaz Ekle");
            Console.WriteLine("3.Cihaz Ac");
            Console.WriteLine("4.Cihaz Kapat");
            Console.WriteLine("5.Ayarla");

            userChoice = int.Parse(Console.ReadLine());
            switch (userChoice)
            {
                case 0:
                    break;
                case 1:
                    foreach (var cihaz in AkilliEv)
                    {
                        cihaz.BilgileriGoster();
                    }
                    break;
            
                case 2:
                    int kimlik;
                    string ad;
                    //Derleyici tur degiskeninin tanimsiz kalabilecegini dusunerek hata verdiginden baslangic degeri verdim.


                    bool kimlikGecerliMi;
                    do
                    {
                        kimlikGecerliMi = true;
                        Console.Write("Cihaz Kimligi(sayi): ");
                        kimlik = int.Parse(Console.ReadLine());
                        foreach (var cihaz in AkilliEv)
                        {
                            if(kimlik == cihaz.Kimlik)
                            {
                                Console.WriteLine("Ayni kimlikte iki cihaz olamaz.");
                                kimlikGecerliMi = false;
                            }
                        }
                    }while(!kimlikGecerliMi);
                    Console.Write("Cihaz Adi: ");
                    ad = Console.ReadLine();
                    bool turGecerliMi = false;
                    Cihaz c = null;
                    while (!turGecerliMi)
                    {
                        Console.Write("Cihaz Turu (0-Lamba, 1-Klima, 2-GuvenlikSistemi): ");
                        int cihazTur = int.Parse(Console.ReadLine());
                        switch (cihazTur)
                        {
                            case 0: c = new Lamba(kimlik, ad);break;
                            case 1: c = new Klima(kimlik, ad); break;
                            case 2: c= new GuvenlikSistemi(kimlik, ad);break;

                            default:
                                Console.WriteLine("Gecersiz Cihaz Turu");
                                break;
                        }
                    }
                    AkilliEv.Add(c);
                    break;
            
                case 3:
                    cihazBulAcKapa(AkilliEv, true);
                    break;

                case 4:
                    cihazBulAcKapa(AkilliEv, false);
                    break;

                case 5:
                    foreach(var cihaz in AkilliEv)
                    {
                        cihaz.BilgileriGoster();
                    }
                    Console.WriteLine("Ayarlamak istediginiz cihazi seciniz(kimlik):");
                    int secim = int.Parse(Console.ReadLine());
                    foreach(var cihaz in AkilliEv)
                    {
                        if(cihaz.Kimlik == secim)
                        {
                            Console.WriteLine("Ayarlamak istediginiz degeri giriniz: ");
                            decimal deger = int.Parse(Console.ReadLine());
                            /**/
                        }
                    }
                    break;
                
                default:
                    Console.WriteLine("Gecersiz Secim");
                    break;
            }
        }   
    }

    static void cihazBulAcKapa(List<Cihaz> AkilliEv ,bool acacakMiyiz)
    {
        bool cihazVarMi = false;
        foreach (var cihaz in AkilliEv)
        {
            cihaz.BilgileriGoster();
        }
        Console.WriteLine("Acmak/Kapatmak istediginiz cihazin ID'sini giriniz: ");
        int AcKapaID = int.Parse(Console.ReadLine());
        foreach (var cihaz in AkilliEv)
        {
            if(cihaz.Kimlik == AcKapaID)
            {
                cihazVarMi = true;
                if (acacakMiyiz)
                {
                    cihaz.Ac();      
                }else
                {
                    cihaz.Kapat();
                }
            }
        }
        if (!cihazVarMi)
        {
            Console.WriteLine("Cihaz Bulunamadi");
        }
    }

}