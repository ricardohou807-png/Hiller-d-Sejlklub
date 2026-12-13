using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;


namespace Hillerød_Sejlklub
{
    internal class Bookingreturn
    {

        public void Bookingreturnmetode(IBookingRepository bookingRepository)
        { 
        Console.WriteLine("Velkommen hjem");
        Console.WriteLine(" ");    
        Console.WriteLine("Indtast dit bookingnr:");    
        bool svar = int.TryParse(Console.ReadLine(), out int bookingId);

            if (svar == true)
            {
                Booking? booking = bookingRepository.getbyID(bookingId);
                if (booking != null)
                { 



                    Console.WriteLine(" ");
                Console.WriteLine("Er båden sejlklar igen J/N? ");
                bool sejlklar = Console.ReadLine()?.Trim().ToUpper() == "J";
                if (sejlklar == true)
                {
                    BookingReturConfirm(booking);
                }
                else
                {
                    BookingReturConfirmVedligehold(booking.BoatId, booking.MedlemId);
                    BookingReturConfirm(booking);
                }
            }
            else
            {
                throw new ArgumentException("Bookingnr. findes ikke.");
            }
        }
        }

        void BookingReturConfirm(Booking booking)
        {
            //Motor Opdatering af Booking ReturEndTime
            Console.WriteLine("Tak for i dag.");

        }

        void BookingReturConfirmVedligehold(int BoatId, int MedlemId)
        {
            //Motor opdatering af vedligeholdesLog 
            Console.WriteLine("Beskriv fejl og mangler");
            string? fejlbesk = Console.ReadLine();
                        
            //BoatID = boatId
            //MemberID = memberId
            //ReportDate = dateTime Now
            //Description = fejlbesk
            //Type = Reparation
         }
    }
}
