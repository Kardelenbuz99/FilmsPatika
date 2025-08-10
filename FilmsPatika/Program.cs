using System;
using System.Collections.Generic;
using System.Linq;

class Dizi
{
    public string Ad { get; set; }
    public int YapimYili { get; set; }
    public string Tur { get; set; }                 // Örn: "Komedi", "Polisiye, Dram"
    public int YayinaBaslangicYili { get; set; }
    public string Yonetmenler { get; set; }         // Metin olarak tutuyoruz (birden çok olabilir)
    public string IlkPlatform { get; set; }
}

// Sadece Komedi listesi için istenen alanlar
class KomediDiziOzet
{
    public string Ad { get; set; }
    public string Tur { get; set; }
    public string Yonetmenler { get; set; }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var diziler = new List<Dizi>();

        while (true)
        {
            Console.WriteLine("\n--- Yeni Dizi Ekle ---");

            var d = new Dizi();
            d.Ad = OkuZorunlu("Dizinin Adı: ");
            d.YapimYili = OkuInt("Yapım Yılı: ");
            d.Tur = OkuZorunlu("Türü (örn: Komedi, Dram): ");
            d.YayinaBaslangicYili = OkuInt("Yayınlanmaya Başlama Yılı: ");
            d.Yonetmenler = OkuZorunlu("Yönetmen(ler): ");
            d.IlkPlatform = OkuZorunlu("Yayınlandığı İlk Platform: ");

            diziler.Add(d);
            Console.WriteLine("✅ Dizi eklendi.");

            if (!OkuEvetHayir("Başka dizi eklemek ister misiniz? (E/H): ")) break;
        }

        // 1) Komedi dizilerinden yeni bir liste (sadece Ad/Tur/Yonetmenler)
        var komediler = diziler
            .Where(x => x.Tur.IndexOf("komedi", StringComparison.OrdinalIgnoreCase) >= 0)
            .Select(x => new KomediDiziOzet
            {
                Ad = x.Ad,
                Tur = x.Tur,
                Yonetmenler = x.Yonetmenler
            })
            .OrderBy(x => x.Ad)
            .ThenBy(x => x.Yonetmenler)
            .ToList();

        // 2) Yeni listenin tüm elemanlarını yazdır (Ad → Yönetmen sıralı)
        Console.WriteLine("\n=== Komedi Dizileri (Ad → Yönetmen sıralı) ===");
        if (komediler.Count == 0)
        {
            Console.WriteLine("Komedi türünde dizi bulunamadı.");
        }
        else
        {
            foreach (var k in komediler)
            {
                Console.WriteLine($"Ad: {k.Ad}");
                Console.WriteLine($"Tür: {k.Tur}");
                Console.WriteLine($"Yönetmen(ler): {k.Yonetmenler}");
                Console.WriteLine(new string('-', 40));
            }
        }

        // (İstersen tüm dizileri de özetle yazdırabiliriz.)
        // YazdırTumDiziler(diziler);
    }

    // ---------------- Yardımcılar ----------------
    static string OkuZorunlu(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            var s = (Console.ReadLine() ?? "").Trim();
            if (!string.IsNullOrWhiteSpace(s)) return s;
            Console.WriteLine("Bu alan boş bırakılamaz!");
        }
    }

    static int OkuInt(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            if (int.TryParse(Console.ReadLine(), out int val)) return val;
            Console.WriteLine("Lütfen sayısal bir değer giriniz!");
        }
    }

    static bool OkuEvetHayir(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            var s = (Console.ReadLine() ?? "").Trim().ToLower();
            if (s == "e" || s == "evet") return true;
            if (s == "h" || s == "hayır" || s == "hayir") return false;
            Console.WriteLine("Lütfen 'E' ya da 'H' giriniz.");
        }
    }

    // İsteğe bağlı: tüm dizileri yazdırmak için
    static void YazdirTumDiziler(List<Dizi> diziler)
    {
        Console.WriteLine("\n=== Tüm Diziler ===");
        foreach (var d in diziler.OrderBy(x => x.Ad).ThenBy(x => x.Yonetmenler))
        {
            Console.WriteLine($"{d.Ad} | {d.YapimYili} | {d.Tur} | {d.YayinaBaslangicYili} | {d.Yonetmenler} | {d.IlkPlatform}");
        }
    }
}
