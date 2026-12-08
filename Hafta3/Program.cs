using System;
using System.Collections;
using System.Collections.Immutable;
using System.Diagnostics.Tracing;
using System.Net;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
/*
    Isim Soyisim: Salih Damar,
    Ogrenci No. 1306250046,
    NYP LAB 3.Hafta Odevi
*/

enum IslemSonucu{
    Basarili,
    CihazBulunamadi,
    KimlikKullaniliyor,
    ZatenAcik,
    ZatenKapali,
    CihazKapali,
    AyarlanamayanCihaz,
    GecersizDeger
}

interface IAyarlanabilir
{
    bool Ayarla(decimal ayarla);
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

abstract class Cihaz
{
    public int Kimlik{get; private set;}
    public string Ad{get; private set;}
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
    }

    public void Kapat()
    {
        AcikMi = false;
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
    
    public bool Ayarla(decimal deger)
    {
        if (deger < 1 || deger > 100)
        {
            return false;
        }
        Parlaklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Parlaklik: {Parlaklik}\n");
    }

}
class Klima: Cihaz, IAyarlanabilir
{
    public decimal HedefSicaklik{get; private set;}
    public Klima(int kimlik, string ad) : base(kimlik, ad)
    {
        HedefSicaklik = 24;
    }

    public bool Ayarla(decimal deger)
    {
        if (deger < 16 || deger > 30)
        {
            return false;
        }
        HedefSicaklik = deger;
        return true;
    }
    
    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine($"Hedef Sicaklik: {HedefSicaklik}\n");
    }
}

class GuvenlikSistemi: Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad){ }

    public override void BilgileriGoster()
    {
        base.BilgileriGoster();
        Console.WriteLine();
    }
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine($"[BILDIRIM] {mesaj}");
    }
}

class CihazYoneticisi
{
    List <Cihaz> cihazlar = new List<Cihaz>();
    IBildirimServisi bildirimServisi;

    public CihazYoneticisi(IBildirimServisi servis)
    {
        bildirimServisi = servis;
    }

    public void CihazEkle(Cihaz cihaz)
    {
        if(CihazBul(cihaz.Kimlik) != null)
        {
            Console.WriteLine("Ayni kimlikte iki cihaz olamaz.");
            return;
        }
        cihazlar.Add(cihaz);
        bildirimServisi.BildirimGonder($"{cihaz.Ad} eklendi.");
    }

    public Cihaz? CihazBul(int kimlik)
    {
        foreach(var cihaz in cihazlar)
        {
            if(cihaz.Kimlik == kimlik)
            {
                return cihaz;
            }
        }
        return null;
    }

    public void CihazlariListele()
    {
        foreach(var cihaz in cihazlar)
        {
            cihaz.BilgileriGoster();
        }
    }

    public void CihazAc(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if(cihaz == null)
        {
            Console.WriteLine("Cihaz Bulunamadi.");
            return;
        }
        cihaz.Ac();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} acildi.");
    }

    public void CihazKapat(int kimlik)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi.");
            return;
        }
        cihaz.Kapat();
        bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatildi.");
    }

    public void CihazAyarla(int kimlik, decimal deger)
    {
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Cihaz bulunamadi.");
            return;
        }
        if (cihaz is IAyarlanabilir ayarlanabilir)
        {
            if (!cihaz.AcikMi)
            {
                Console.WriteLine("Cihaz acik degil, ayar uygulanamadi.");
            }
            else if (ayarlanabilir.Ayarla(deger))
            {
                bildirimServisi.BildirimGonder($"{cihaz.Ad} {deger} degerine ayarlandi.");
            }
            else
            {
                Console.WriteLine("Girilen deger gecerli aralikta degil (Lamba: 1-100, Klima: 16-30).");
            }
        }
        else
        {
            Console.WriteLine("Bu cihaz ayarlanamaz.");
        }
    }
}

class Program
{

    static void Main()
    {
        IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
        CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

        yonetici.CihazEkle(new Lamba(1, "Salon Lamba"));
        yonetici.CihazEkle(new Klima(1, "Salon Klima"));
        yonetici.CihazEkle(new GuvenlikSistemi(3, "Salon Kamera"));
        
        int userChoice = 1;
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
                    yonetici.CihazlariListele();
                    break;

                case 2:
                    CihazEkleMenusu(yonetici);
                    break;

                case 3:
                    yonetici.CihazlariListele();
                    Console.Write("Acmak istediginiz cihazin kimligi: ");
                    if (int.TryParse(Console.ReadLine(), out int acKimlik))
                    {
                        yonetici.CihazAc(acKimlik);
                    }
                    else
                    {
                        Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                    }
                    break;

                case 4:
                    yonetici.CihazlariListele();
                    Console.Write("Kapatmak istediginiz cihazin kimligi: ");
                    if (int.TryParse(Console.ReadLine(), out int kapatKimlik))
                    {
                        yonetici.CihazKapat(kapatKimlik);
                    }
                    else
                    {
                        Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                    }
                    break;

                case 5:
                    yonetici.CihazlariListele();
                    Console.Write("Ayarlamak istediginiz cihazin kimligi: ");
                    if (!int.TryParse(Console.ReadLine(), out int ayarKimlik))
                    {
                        Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                        break;
                    }
                    Console.Write("Yeni deger (Lamba: 1-100, Klima: 16-30): ");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal deger))
                    {
                        Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
                        break;
                    }
                    yonetici.CihazAyarla(ayarKimlik, deger);
                    break;

                default:
                    Console.WriteLine("Gecersiz Secim");
                    break;
            }
        }   
    }
    static void CihazEkleMenusu(CihazYoneticisi yonetici)
    {
        int kimlik = 0;
        bool kimlikGecerliMi = false;
        while (!kimlikGecerliMi)
        {
            Console.Write("Cihaz Kimligi (sayi): ");
            if (!int.TryParse(Console.ReadLine(), out kimlik))
            {
                Console.WriteLine("Gecersiz girdi, lutfen sayi giriniz.");
            }
            else if (yonetici.CihazBul(kimlik) != null)
            {
                Console.WriteLine("Ayni kimlikte iki cihaz olamaz.");
            }
            else
            {
                kimlikGecerliMi = true;
            }
        }

        Console.Write("Cihaz Adi: ");
        string ad = Console.ReadLine() ?? "";

        Cihaz? yeniCihaz = null;
        while (yeniCihaz == null)
        {
            Console.Write("Cihaz Turu (0-Lamba, 1-Klima, 2-GuvenlikSistemi): ");
            string tur = Console.ReadLine() ?? "";
            switch (tur)
            {
                case "0": yeniCihaz = new Lamba(kimlik, ad); break;
                case "1": yeniCihaz = new Klima(kimlik, ad); break;
                case "2": yeniCihaz = new GuvenlikSistemi(kimlik, ad); break;
                default:
                    Console.WriteLine("Gecersiz Cihaz Turu");
                    break;
            }
        }

        yonetici.CihazEkle(yeniCihaz);

    }
}