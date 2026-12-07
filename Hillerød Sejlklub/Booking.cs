using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;


public class Booking
{
    public int BookingId { get; set; }

    public int MedlemId { get; set; }

    public int BootId { get; set; }

    public string Havn { get; set; }
    public DateTime BookingStartTime { get; set; }

    public DateTime? BookingEndTime { get; set; }
    public bool Activebooking { get; set; }

    public Booking(int bookingid, int medlemId, int bootId, string havn, string bookingstartTime, string bookingendTime, bool ativebooking)
    {
        BookingId = bookingid;
        MedlemId = medlemId;
        BootId = bootId;
        Havn = havn;
        BookingStartTime = DateTime.ParseExact(bookingstartTime, "dd-MM-yyyy HH:mm", null);
        BookingEndTime = DateTime.ParseExact(bookingendTime, "dd-MM-yyyy HH:mm", null);
        Activebooking = Activebooking;

    }
    public override string ToString()
    {
        return $"MedlemId: {MedlemId}\nBådeId: {BootId}\nHavn: {Havn}\nStartTime: {BookingStartTime}\nEndTime: {BookingEndTime}";
    }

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

    public string addbooking()
    {
        // Motor
        return "Tilføjet booking";
    }

    public string deactivebooking()
    {
        // Motor
        return "Deaktiveret booking";

    }

    public string updatebooking()
    {
        // Motor
        return "Udpate booking";

    }

    public string getbyID()
    {
        // Motor
        Console.WriteLine("Indtast bookingnummer > 8000");
        int soeg = int.Parse(Console.ReadLine());

        return "Søgning af booking";

    }



}
