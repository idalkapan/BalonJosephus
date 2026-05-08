using System;
using System.Collections.Generic;
using System.Xml.Linq;


public class BalonManagar
{
    private readonly DaireselBagliListe _list;

    private readonly string[] _renkler = { "Kırmızı", "Yeşil", "Mavi", "Sarı", "Turuncu", "Mor" };
    private readonly Random _random = new Random();

    public BalonManagar(int m)
    {
        _list = new DaireselBagliListe();
        for (int i = 0; i < m; i++)
        {

            var balon = GenerateRandomBalloons();
            _list.NodeEkle(balon);
        }
    }

    private List<string> GenerateRandomBalloons()
    {
        int balonSayisi = _random.Next(1, 11); // 1 ile 10 arasında balon sayısı

        var balon = new List<string>();
        for (int k = 0; k < balonSayisi; k++)
        {
            balon.Add(_renkler[_random.Next(_renkler.Length)]);
        }
        return balon;
    }

    public void StartGame(int n, bool silent = false)
    {
        var current = _list.Head;
         var onceki = GetPreviousNode(_list.Head);

        if (!silent)
        {
            Console.WriteLine("Başlangıç durumları:");
            _list.KatlariYazdir();
        }

        int katno = 1; // Kat numarasını tutarim

        while (_list.Head != null) // Listenin tamamen boşalmasını kontrol ettimm
        {
            if (!silent)
            {
                Console.WriteLine($"\nKat {katno++}=");
            }

            while (current.Balon.Count > 0)
            {
                int balonIndexi = (n - 1) % current.Balon.Count;
                string patlayanBalon = current.Balon[balonIndexi];

                current.Balon.RemoveAt(balonIndexi);

                if (!silent)
                {
                    Console.WriteLine($"Patlatılan balon: {patlayanBalon}");
                    KalanBalonlar(current.Balon);
                }
            }

            // Eğer katta balon kalmadıysa, referansları güncelledımm
            if (current.Balon.Count == 0)
            {
                if (!silent)
                {
                    Console.WriteLine($"Kat {katno - 1} tamamen boşaltıldı");
                }

                onceki.Next = current.Next;

                if (current == _list.Head)
                {

                    _list.Head = current.Next;
                    if (_list.Head == current)
                    {
                        _list.Head = null; // Tüm liste boşaldı
                        break;
                    }
                }
            }

            onceki = current;
            current = current.Next;
        }

        if (!silent)
        {

            Console.WriteLine("\nTüm balonlar patlatıldı!");

        }
    }

    private Node GetPreviousNode(Node node)
    {
        var current = node;
        while (current.Next != node)
        {
            current = current.Next;
        }
        return current;
    }

    private void KalanBalonlar(List<string> balon)
    {
        if (balon.Count > 0)
            Console.WriteLine($"Kalan balonlar: {string.Join(", ", balon)}");
        else
            Console.WriteLine("Bu katta balon kalmadı.");
    }
}
