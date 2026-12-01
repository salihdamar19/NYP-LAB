using System;
using System.Collections;
using System.Collections.Immutable;
using System.Diagnostics.Tracing;
using System.Net;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
/*
    Isim Soyisi: Salih Damar,
    Ogrenci No. 1306250046,
    NYP LAB 2.Hafta Odevi
*/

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
            Console.WriteLine("Acik");
        }
        else
        {
            Console.WriteLine("Kapali");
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
                Console.WriteLine("Girilen parlaklik degeri 1-100 arasinda olmali.");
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
        Console.WriteLine($"Parlaklik: {Parlaklik}\n\n");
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
        Console.WriteLine($"Hedef Sicaklik: {HedefSicaklik}\n\n");
    }
}

class GuvenlikSistemi: Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad){}
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine("\n");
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

            if(!int.TryParse(Console.ReadLine(), out int girdi))
            {
                Console.WriteLine("Gecersiz secim, lutfen sayi giriniz: ");
                continue;
            }
            userChoice = girdi;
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
                    int kimlik = 0;
                    string ad;

                    bool kimlikGecerliMi;
                    do
                    {
                        kimlikGecerliMi = true;
                        Console.WriteLine("Cihaz Kimligi(sayi): ");
                        if(!int.TryParse(Console.ReadLine(), out int kimlikGirdi))
                        {
                            Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                            kimlikGecerliMi = false;
                            continue;
                        }
                        kimlik = kimlikGirdi;
                        if(cihazBul(AkilliEv, kimlik) != null)
                        {
                            Console.WriteLine("Ayni kimlikte iki cihaz olamaz.");
                            kimlikGecerliMi = false;
                        }
                    }while(!kimlikGecerliMi);
                    Console.Write("Cihaz Adi: ");
                    ad = Console.ReadLine();
                    bool turGecerliMi = false;
                    Cihaz c = null;
                    while (!turGecerliMi)
                    {
                        Console.Write("Cihaz Turu (0-Lamba, 1-Klima, 2-GuvenlikSistemi): ");
                        if(!int.TryParse(Console.ReadLine(), out int turGirdi))
                        {
                            Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                            continue;
                        }
                        int cihazTur = turGirdi;
                        

                        switch (cihazTur)
                        {
                            case 0: c = new Lamba(kimlik, ad);turGecerliMi=true;break;
                            case 1: c = new Klima(kimlik, ad);turGecerliMi=true;break;
                            case 2: c= new GuvenlikSistemi(kimlik, ad);turGecerliMi=true;break;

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
                    if(!int.TryParse(Console.ReadLine(), out int ayarlaGirdi))
                    {
                        Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                        continue;
                    }
                    int ayarlaKimlik = ayarlaGirdi;
                    Cihaz bulunanCihaz = cihazBul(AkilliEv, ayarlaKimlik);
                    if(bulunanCihaz != null)
                    {
                        if(bulunanCihaz is IAyarlanabilir ayarlanabilir)
                        {
                            Console.WriteLine("Ayarlamak istediginiz degeri giriniz: ");
                            if(!decimal.TryParse(Console.ReadLine(), out decimal degerGirdi))
                            {
                                Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                                continue;
                            }
                            decimal deger = degerGirdi;
                            ayarlanabilir.Ayarla(deger);
                        }
                        else
                        {
                            Console.WriteLine("Bu cihaz ayarlanamaz.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Cihaz bulunamadi.");
                    }


                    break;
                
                default:
                    Console.WriteLine("Gecersiz Secim");
                    break;
            }
        }   
    }

    static Cihaz cihazBul(List<Cihaz> AkilliEv, int arananID)
    {
        foreach(var cihaz in AkilliEv)
        {
            if(cihaz.Kimlik == arananID)
            {
                return cihaz;
            }
        }
        return null;
    }

    static void cihazBulAcKapa(List<Cihaz> AkilliEv ,bool acacakMiyiz)
    {
        foreach (var cihaz in AkilliEv)
        {
            cihaz.BilgileriGoster();
        }
        Console.WriteLine("Acmak/Kapatmak istediginiz cihazin ID'sini giriniz: ");
        if(!int.TryParse(Console.ReadLine(), out int AcKapaIDGirdi))
        {
            Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
            return;
        }
        int AcKapaID = AcKapaIDGirdi;
        Cihaz c = cihazBul(AkilliEv, AcKapaID);
        if (c != null)
        {

            if (acacakMiyiz)
            {
                c.Ac();
            }else
            {
                c.Kapat();
            }
        }
        else
        {
            Console.WriteLine("Cihaz Bulunamadi");
        }
    }

}