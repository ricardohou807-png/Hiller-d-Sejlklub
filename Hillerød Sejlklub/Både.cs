using System;
using System.Collections.Generic;
using System.Text;
using Hillerød_Sejlklub;


    public class Både
    {
    public int BoatId { get; set; }
    
    public string BoatName { get; set; }
    
    public string Type { get; set; }
  
    public string Model { get; set; }
    
    public double Length { get; set; }

    public int ByggeÅr { get; set; }

    public List<VedligeholdelsesLog> reports = new List<VedligeholdelsesLog>();

    public Både(int id,string boatName,string type,string model,double length,int byggeÅr)
    {
        BoatId = id;
        BoatName = boatName;
        Type = type;
        Model = model;
        Length = length;
        ByggeÅr = byggeÅr;
        reports = new List<VedligeholdelsesLog>();
    }

    public override string ToString()
    {
        return $"Navn: {BoatName}\nId: {BoatId}\nType: {Type}\nModel: {Model}\nLængde: {Length}\nByggeår: {ByggeÅr}\n";
    }
    }
    
