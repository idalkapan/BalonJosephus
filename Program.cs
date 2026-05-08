using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        var testEtme = new (int m, int n)[]
        {
            // ve n kendimkoydum deneme için 
            (5, 2),  //1.degerler
            (3, 3),   //2d egerler
            (2, 4) ,//3.degerler
        };

        foreach (var (m, n) in testEtme)
        {
            Console.WriteLine($"\nOYUN Başlıyor: m = {m}, n = {n}");
            var manager = new BalonManagar(m);
            manager.StartGame(n);
        }

        Console.WriteLine("\n         PERFORMANS TESTİ   ");
        BilgisayarPerformans();
    }

    static void BilgisayarPerformans()
    {
        int testsayisi = 0;
        var zaman = new Stopwatch();
        zaman.Start();

        while (zaman.Elapsed.TotalSeconds < 1) // 1 saniye boyunca çalıştırIR
        {
            var manager = new BalonManagar(5); // Rastgele bir m değeri (örneğin 5)
            manager.StartGame(2, silent: true);  // Sessiz modda çalıştır
            testsayisi++;
        }

        zaman.Stop();
        Console.WriteLine($"\nBilgisayarr 1 saniyede  {testsayisi} balon problemi çözebilior.");
    }
}