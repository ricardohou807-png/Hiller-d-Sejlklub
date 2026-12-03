using System;
using System.Collections.Generic;
using System.Text;


    public class Begivenheder
    {
    public string EventName { get; set; }
    public string Description{ get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Location { get; set; }        

    public string Picture { get; set; }

    public Begivenheder(int id,string name,string description,DateTime startTime,DateTime endTime,string location, string picture)
    {
        
        EventName = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        Location = location;
        Picture = picture;
    }   

    public override string ToString()
    { 
    
        return $"Id: {Id}\nNavn: {Event Name}\nBeskrivelse: {Description}\nStarttid: {StartTime}\nSluttid: {EndTime}\nLokation:{Location}";
    }
}
