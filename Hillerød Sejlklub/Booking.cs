using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;


  public class Booking

{
 public int Id { get; set; }

public int MedlemId { get; set; }

public int BådeId { get; set; }

public DateTime StartTime { get; set; }

public DateTime EndTime { get; set; }

    
public Booking(int id, int memberId, int machineId, DateTime startTime, DateTime endTime)
{
    Id = id;
    MedlemId = memberId;
    BådeId = machineId;
    StartTime = startTime;
    EndTime = endTime;
}
}

