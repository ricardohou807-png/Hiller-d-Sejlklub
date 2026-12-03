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
public DateTime BookingStartTime { get; set; }

public DateTime? BookingEndTime { get; set; }

    
public Booking(int bookingid, int medlemId, int bådeId,string havn, string bookingstartTime, string bookingendTime)
{
    BookingId = bookingid;
    MedlemId = medlemId;
    BådeId = bådeId;
    Havn = havn;
    BookingStartTime = DateTime.ParseExact(bookingstartTime, "dd-MM-yyyy HH:mm", null);
    BookingEndTime = DateTime.ParseExact(bookingendTime, "dd-MM-yyyy HH:mm", null);

    }
//    public override string ToString()
//    {
//        return $"MedlemId: {MedlemId}\nBådeId: {BådeId}\nHavn: {Havn}\nStartTime: {StartTime}\nEndTime: {EndTime}";
//    }   

    //Metode til at finde både som er ude at sejlepå nuværende tidspunkt

    public void Getactiveboat(string BootName)
{
    if (BookingStartTime <= DateTime.Now && BookingEndTime != null)
    {
        Console.WriteLine($"{BootName} sejler og forventes hjemme {BookingEndTime}");
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine("Er hjemme");
    }
}
}
