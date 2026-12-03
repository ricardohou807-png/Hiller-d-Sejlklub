using System;
using System.Collections.Generic;
using System.Text;


    public class Begivenheder
    {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description{ get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Location { get; set; }        

    public string Picture { get; set; }

    public Begivenheder(int id,string name,string description,DateTime startTime,DateTime endTime,string location, string picture)
    {
        Id = id;
        Name = name;
        Description = description;
        StartTime = startTime;
        EndTime = endTime;
        Location = location;
        Picture = picture;
    }   

    public override string ToString()
    {
        return $"Id: {Id}\nNavn: {Name}\nBeskrivelse: {Description}\nStarttid: {StartTime}\nSluttid: {EndTime}\nLokation:{Location}";
    }
}
