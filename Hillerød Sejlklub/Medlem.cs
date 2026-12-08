using System;
using System.Collections.Generic;
using System.Text;


    public class Medlem
    {
    public int MemberId { get; set; }

    public string MemberName { get; set; }

    public string Phone { get; set; }

    public MemberType Type { get; set; }

    public Medlem (int id,string name,string phone, MemberType memberType)
    {
        MemberId = id;
        MemberName = name;
        Phone = phone;
        Type = memberType;

    }

    public override string ToString()
    {
        return $"Id: {MemberId}\nNavn: {MemberName}\nTlf.: {Phone}\nType: {Type}";
    }
    public enum MemberType
    {
        Admin,
        Bestyrelse,
        Medlem
    }

    }


