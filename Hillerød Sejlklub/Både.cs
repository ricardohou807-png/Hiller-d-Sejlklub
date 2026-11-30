using System;
using System.Collections.Generic;
using System.Text;


    public class Både
    {
    public int Id { get; set; }
    
    public string Name { get; set; }
    
    public string Type { get; set; }
  
    public string Model { get; set; }
    
    public double Length { get; set; }

    public int ByggeÅr { get; set; }
  


    public Både(int id,string type,string model,double length,int byggeÅr,string name)
    {
        Id = id;
        Name = name;
        Type = type;
        Model = model;
        Length = length;
        ByggeÅr = byggeÅr;
       
    }

    public override string ToString()
    {
        return $"Navn: {Name}\nId: {Id}\nType: {Type}\nModel: {Model}\nLængde: {Length}\nByggeår: {ByggeÅr}\n";
    }
    }
    
