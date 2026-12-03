using System;
using System.Collections.Generic;
using System.Text;


    public class Medlem
    {
    public int Id { get; set; }

    public string Name { get; set; }

    public string Phone { get; set; }

    public Medlem (int id,string name,string phone)
    {
        Id = id;
        Name = name;
        Phone = phone;

    }

    public override string ToString()
    {
        return $"Id: {Id}\nNavn: {Name}\nTlf.: {Phone}";
    }
    }


