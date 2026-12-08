using System;
using System.Collections.Generic;
using System.Text;

namespace Hillerød_Sejlklub
{
    public class BookingRepositoryDict : IBookingRepository
    {

        Dictionary<int, Booking> bookings = new();

        //   public override string ToString()
        // {
        //       return $"MedlemId: {MedlemId}\nBådeId: {BootId}\nHavn: {Havn}\nStartTime: {BookingStartTime}\nEndTime: {BookingEndTime}";
        //    }

        //Metode til at finde både som er ude at sejlepå nuværende tidspunkt

        public void Getactiveboat(string BootName)
        {
            foreach (Booking booking in bookings.Values)
            {
                if (booking.BookingStartTime <= DateTime.Now && booking.BookingEndTime != null)
                {
                    Console.WriteLine($"{BootName} sejler og forventes hjemme {booking.BookingEndTime}");
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("Er hjemme");
                }
            }
        }

       
    

        public string addbooking(Booking booking)
        {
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
}
