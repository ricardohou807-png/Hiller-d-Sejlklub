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
    
   public  List<Medlem> Participants { get; set; }

    public Begivenheder(string name,string description,DateTime startTime,DateTime endTime,string location)
    {
        
        EventName = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        Location = location;
        Participants = new List<Medlem>();

    }
    
  public override string ToString()
    { 
    
        return $"Navn: {EventName}\nBeskrivelse: {Description}\nStarttid: {StartTime}\nSluttid: {EndTime}\nLokation:{Location}\nDeltagere: {string.Join(", ", Participants.Select(p => p.MemberName))}";
    }
}
