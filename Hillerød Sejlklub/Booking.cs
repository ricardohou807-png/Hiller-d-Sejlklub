using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

public enum BookingType
{
    Booking,
    Vedligeholdelse,
    Reparation
}

public class Booking
{
    public int BookingId { get; set; }

    public int MedlemId { get; set; }

    public int BootId { get; set; }

    public string Havn { get; set; }
    public DateTime BookingStartTime { get; set; }

    public DateTime? BookingEndTime { get; set; }
    public bool Activebooking { get; set; }
    public BookingType BookingKategori { get; set; }

    public Booking(int bookingid, int medlemId, int bootId, string havn, string bookingstartTime, string bookingendTime, bool activebooking, BookingType bookingKategori)
    {
        BookingId = bookingid;
        MedlemId = medlemId;
        BootId = bootId;
        Havn = havn;
        BookingStartTime = DateTime.ParseExact(bookingstartTime, "dd-MM-yyyy HH:mm", null);
        BookingEndTime = DateTime.ParseExact(bookingendTime, "dd-MM-yyyy HH:mm", null);
        Activebooking = activebooking;
        BookingKategori = bookingKategori;
    }
}






