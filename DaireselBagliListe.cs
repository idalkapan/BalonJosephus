using System;
using System.Collections.Generic;
using System.Xml.Linq;


public class DaireselBagliListe
{
    public Node Head { get; set; }
    private Node Tail;

    public void NodeEkle(List<string> balloons)
    {
        var newNode = new Node { Balon = balloons };
        if (Head == null)
        {
            Head = newNode;
            Tail = newNode;
            Tail.Next = Head; // Dairesel yapı
        }
        else
        {
            Tail.Next = newNode;
            Tail = newNode;
            Tail.Next = Head;
        }
    }

    public void KatlariYazdir()
    {
        if (Head == null) return;

        var current = Head;
        int kat = 1;

        do
        {
            Console.WriteLine($" Kat  {kat++}: {string.Join(", ", current.Balon)}");
            current = current.Next;

        } while (current != Head);
    }
}

