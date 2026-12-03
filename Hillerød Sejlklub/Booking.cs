using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;


  public class Booking

{
 public int BookingId { get; set; }

public int MedlemId { get; set; }

public int BådeId { get; set; }

public string Havn { get; set; }
public DateTime StartTime { get; set; }

public DateTime? EndTime { get; set; }

    
public Booking(int bookingid, int medlemId, int bådeId,string havn, string startTime, string endTime)
{
    BookingId = bookingid;
    MedlemId = medlemId;
    BådeId = bådeId;
    Havn = havn;
    StartTime = DateTime.ParseExact(startTime, "dd-MM-yyyy HH:mm", null);
    EndTime = DateTime.ParseExact(endTime, "dd-MM-yyyy HH:mm", null);

    }
//    public override string ToString()
//    {
//        return $"MedlemId: {MedlemId}\nBådeId: {BådeId}\nHavn: {Havn}\nStartTime: {StartTime}\nEndTime: {EndTime}";
//    }   

    //Metode til at finde både som er ude at sejlepå nuværende tidspunkt

    public void Getactiveboat(string BootName) 
    {
        if(StartTime <= DateTime.Now && EndTime != null)
        {  
            Console.WriteLine($"{BootName} sejler");
            Console.ReadLine();
        }
    else
        {
            Console.WriteLine("?");
        }
    }
}

