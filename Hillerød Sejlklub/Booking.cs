using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;


  public class Booking

{
 public int Id { get; set; }

public int MedlemId { get; set; }

public int BådeId { get; set; }

public string Havn { get; set; }
public DateTime StartTime { get; set; }

public DateTime EndTime { get; set; }

    
public Booking(int id, int medlemId, int bådeId,string havn, DateTime startTime, DateTime endTime)
{
    Id = id;
    MedlemId = medlemId;
    BådeId = bådeId;
    Havn = havn;
    StartTime = startTime;
    EndTime = endTime;
}
    public override string ToString()
    {
        return $"Id: {Id}\nMedlemId: {MedlemId}\nBådeId: {BådeId}\nHavn: {Havn}\nStartTime: {StartTime}\nEndTime: {EndTime}";
    }   
}

