using System;
using System.Collections.Generic;
using System.Text;


    public class Begivenheder
    {
    public string Navn { get; set; }

    public Begivenheder(string navn)
    {
        Navn = navn;
    }

    public override string ToString()
    {
        return $"Navn: {Navn}";
    }
}
