using System;

namespace ProduktBinding_3TFgr1
{
    public class Produkt
    {
        public String Symbol { get; set;}
        public String Nazwa { get; set;}
        public int LiczbaSztuk { get; set;}

        public String Magazyn { set; get; }

        public Produkt(String symbol, String nazwa, int liczbasztuk, String magazyn )
        {
            Symbol = symbol;
            Nazwa = nazwa;
            Magazyn = magazyn;
            LiczbaSztuk = liczbasztuk;    
            
        }

        public override string ToString()
        {
            return String.Format("{0}, {1}, {2}, {3}", Symbol, Nazwa, Magazyn, LiczbaSztuk);
        }


    }
}
