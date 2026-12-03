using System;
using System.Collections.Generic;
using System.Text;


    public class Medlem
    {
    public int MemberId { get; set; }

    public string MemberName { get; set; }

    public string Phone { get; set; }

    public Medlem (int id,string name,string phone)
    {
        MemberId = id;
        MemberName = name;
        Phone = phone;

    }

    public override string ToString()
    {
        return $"Id: {MemberId}\nNavn: {MemberName}\nTlf.: {Phone}";
    }
    }


